using LiveSplit.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LiveSplit.SpeedGuidesLive;

public partial class SGLGuideEditor : Form
{
    private readonly LiveSplitState m_state;

    private Guide m_guide = null;
    private BindingList<Guide.Split> m_noteElements = [];
    private int m_noteHash;

    private string m_beforeCellEdit;
    private List<UndoItem> m_undoCells = [];
    private class UndoItem
    {
        public int RowIndex { get; set; }
        public int ColumnIndex { get; set; }
        public string Note { get; set; }

        public UndoItem(int columnIndex, int rowIndex, string note)
        {
            this.ColumnIndex = columnIndex;
            this.RowIndex = rowIndex;
            this.Note = note;
        }
    }

    public SGLGuideEditor(LiveSplitState state)
    {
        InitializeComponent();
        m_state = state;

        LoadGuide();
        ValidateGuide(m_guide, m_state);

        guideGrid.AutoGenerateColumns = false;
        ItemName.DataPropertyName = nameof(Guide.Split.Name);
        ItemNote.DataPropertyName = nameof(Guide.Split.Note);
        SetupNoteElements();

        m_noteHash = GetNoteHash(m_guide);
    }

    private void SGLGuideEditor_Load(object sender, EventArgs e)
    {
        // Subsplits 用に親区間の背景色を変える
        if (m_noteElements.Any(i => i.Name.StartsWith("-")))
        {
            DataGridViewCellStyle sectionStyle = new()
            {
                BackColor = System.Drawing.Color.LightYellow,
            };

            var sectionHeader = m_noteElements.Select((item, index) => new { item, index })
                                              .Where(i => !i.item.Name.StartsWith("-"))
                                              .Select(i => i.index);
            foreach (int index in sectionHeader)
            {
                guideGrid.Rows[index].DefaultCellStyle = sectionStyle;
            }
        }

        // 計測中以外のタイマー状態の行の背景色を変える
        DataGridViewCellStyle phaseStyle = new()
        {
            BackColor = System.Drawing.Color.Lavender,
        };

        var phasesGuides = guideGrid.Rows.Cast<DataGridViewRow>().Reverse().Take(m_guide.Phases.Count);
        foreach (DataGridViewRow row in phasesGuides)
        {
            row.DefaultCellStyle = phaseStyle;
        }
    }

    private void SGLGuideEditor_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!SavedCheckAndCanDo())
        {
            e.Cancel = true;
        }
    }

    private void SGLGuideEditor_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.S)
        {
            SaveGuide();
            return;
        }
        if (e.Control && e.KeyCode == Keys.R)
        {
            ReloadGuide();
            return;
        }
        if (e.Control && e.KeyCode == Keys.W)
        {
            Close();
            return;
        }
    }

    private void SetupNoteElements()
    {
        m_noteElements.Clear();

        if (null == m_guide)
        {
            return;
        }

        m_noteElements = [..m_guide.Splits, ..m_guide.Phases];
        guideGrid.DataSource = null;
        guideGrid.DataSource = m_noteElements;
    }

    private void LoadGuide()
    {
        m_guide = Guide.Load(m_state.Run.FilePath);
        if (null == m_guide)
        {
            m_guide = new Guide();
        }
    }
    private void SaveGuide()
    {
        m_guide?.Save(m_state.Run.FilePath);

        lblHint.Text = $"Saved: {DateTime.Now}";
        m_noteHash = GetNoteHash(m_guide);
    }
    private void ReloadGuide()
    {
        if (!SavedCheckAndCanDo())
        {
            return;
        }

        LoadGuide();
        ValidateGuide(m_guide, m_state);
        SetupNoteElements();
        SGLGuideEditor_Load(this, null);

        lblHint.Text = $"Reloaded: {DateTime.Now}";
        m_noteHash = GetNoteHash(m_guide);
    }
    private bool SavedCheckAndCanDo()
    {
        int hash = GetNoteHash(m_guide);
        if (hash == m_noteHash)
        {
            return true;
        }

        guideGrid.EndEdit();
        DataGridViewEditMode prevEditMode = guideGrid.EditMode;
        guideGrid.EditMode = DataGridViewEditMode.EditProgrammatically;
        DialogResult result = MessageBox.Show(this,
            "Your Notes have been updated but not yet saved.\nDo you want to save your notes now?", "Save notes?",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        BeginInvoke(new Action(() =>
        {
            guideGrid.EditMode = prevEditMode;
        }));

        if (result == DialogResult.Yes)
        {
            SaveGuide();
            return true;
        }
        if (result == DialogResult.No)
        {
            return true;
        }

        return false;
    }

    // Check the guide and make sure that all of the splits are in the guide
    public static void ValidateGuide(Guide guide, LiveSplitState state)
    {
        guide.Name = state.Run.GameName;
        guide.Category = state.Run.CategoryName;

        List<Guide.Split> prevSplits = guide.Splits;
        guide.Splits = [];
        foreach (ISegment split in state.Run)
        {
            bool found = false;
            for (int i = 0; i < prevSplits.Count; ++i)
            {
                Guide.Split guideSplit = prevSplits[i];
                if (split.Name == guideSplit.Name)
                {
                    found = true;
                    prevSplits.RemoveAt(i);
                    guide.Splits.Add(guideSplit);
                    break;
                }
            }

            if (!found)
            {
                guide.Splits.Add(new Guide.Split(split.Name));
            }
        }

        List<Guide.Phase> prevPhases = guide.Phases;
        guide.Phases = [];
        foreach (TimerPhase phase in Enum.GetValues(typeof(TimerPhase)))
        {
            bool found = false;
            for (int i = 0; i < prevPhases.Count; ++i)
            {
                Guide.Phase guidePhase = prevPhases[i];
                if (phase == guidePhase.TimerPhase)
                {
                    found = true;
                    prevPhases.RemoveAt(i);
                    guide.Phases.Add(guidePhase);
                    break;
                }
            }

            if (!found)
            {
                guide.Phases.Add(new(phase));
            }
        }
    }

    private static int GetNoteHash(Guide guide)
    {
        int hash = 1;
        for (int i = 0; i < guide.Splits.Count; i++)
        {
            string note = guide.Splits[i].Note;
            hash ^= note.GetHashCode() * (i + 1);
        }

        for (int i = 0; i < guide.Phases.Count; i++)
        {
            string note = guide.Phases[i].Note;
            hash ^= note.GetHashCode() * (i + 1);
        }

        return hash;
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        SaveGuide();
    }
    private void reloadButton_Click(object sender, EventArgs e)
    {
        ReloadGuide();
    }

    private void guideGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.ColumnIndex >= 0 || 0 > e.RowIndex || m_guide.Splits.Count - 1 < e.RowIndex)
        {
            return;
        }

        // セルを描画
        e.Paint(e.ClipBounds, DataGridViewPaintParts.All);

        // 行番号を描画
        TextRenderer.DrawText(
            e.Graphics,
            (e.RowIndex + 1).ToString(),
            e.CellStyle.Font,
            e.CellBounds,
            e.CellStyle.ForeColor,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        e.Handled = true;
    }

    /// <summary>
    /// セル編集モードでの編集内容に対するUndo履歴を残す
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void guideGrid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
    {
        m_beforeCellEdit = guideGrid[e.ColumnIndex, e.RowIndex].Value?.ToString() ?? "";
    }
    private void guideGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        DataGridViewCell cell = guideGrid[e.ColumnIndex, e.RowIndex];
        string afterCellEdit = cell.Value?.ToString() ?? "";
        if (!afterCellEdit.Equals(m_beforeCellEdit))
        {
            SetUndoCell(cell, m_beforeCellEdit);
        }
    }

    /// <summary>
    /// セル編集において特定のキー入力に対する処理
    /// ここでの処理はあくまでセル単位での編集に対する処理で、セル内の編集モードは対象外
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void guideGrid_KeyDown(object sender, KeyEventArgs e)
    {
        if (guideGrid.GetCellCount(DataGridViewElementStates.Selected) <= 0)
        {
            return;
        }

        if (e.Control && e.KeyCode == Keys.Z)
        {
            KeyDownUndo();
            e.Handled = true;
            return;
        }
        if (e.Control && e.KeyCode == Keys.C)
        {
            KeyDownCopy();
            e.Handled = true;
            return;
        }
        if (e.Control && e.KeyCode == Keys.V)
        {
            SetUndoCells(guideGrid.SelectedCells);
            KeyDownPaste();
            e.Handled = true;
            return;
        }
        if (e.Control && e.KeyCode == Keys.X)
        {
            SetUndoCells(guideGrid.SelectedCells);
            KeyDownCopy();
            KeyDownDelete();
            e.Handled = true;
            return;
        }
        if (e.Control && e.KeyCode == Keys.D)
        {
            SetUndoCells(guideGrid.SelectedCells);
            KeyDownCopyFromUpperCell();
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.Delete)
        {
            SetUndoCells(guideGrid.SelectedCells);
            KeyDownDelete();
            e.Handled = true;
            return;
        }
    }
    private void KeyDownUndo()
    {
        if (m_undoCells.Count <= 0)
        {
            return;
        }

        List<UndoItem> beforeUndo = [];
        foreach (UndoItem item in m_undoCells)
        {
            int columnIndex = item.ColumnIndex;
            int rowIndex = item.RowIndex;
            beforeUndo.Add(new(columnIndex, rowIndex, guideGrid[columnIndex, rowIndex].Value?.ToString() ?? ""));
        }

        foreach (UndoItem item in m_undoCells)
        {
            guideGrid[item.ColumnIndex, item.RowIndex].Value = item.Note;
        }

        m_undoCells = beforeUndo;
    }
    private void SetUndoCells(DataGridViewSelectedCellCollection cells)
    {
        m_undoCells.Clear();
        foreach (DataGridViewCell cell in cells)
        {
            m_undoCells.Add(new(cell.ColumnIndex, cell.RowIndex, cell.Value?.ToString() ?? ""));
        }
    }
    private void SetUndoCell(DataGridViewCell cell, string beforNote)
    {
        m_undoCells.Clear();
        m_undoCells.Add(new(cell.ColumnIndex, cell.RowIndex,beforNote));
    }
    private void KeyDownDelete()
    {
        // 選択範囲のセルを１つずつ処理
        foreach (DataGridViewCell cell in guideGrid.SelectedCells)
        {
            if (cell.ReadOnly)
            {
                continue;
            }

            cell.Value = null;
        }
    }
    private void KeyDownCopy()
    {
        // SelectedCells は選択のしかたによって順番が変わるので、
        // 常に上の行、左の列から処理したいなら取り出して並び替える必要がある
        var rowsGroup = guideGrid.SelectedCells.Cast<DataGridViewCell>()
                                               .GroupBy(c => c.RowIndex)
                                               .OrderBy(g => g.Key);

        StringBuilder sb = new();
        foreach (var rowGroup in rowsGroup)
        {
            var cells = rowGroup.OrderBy(c => c.ColumnIndex);
            foreach (var cell in cells)
            {
                string tsvField = IOHelper.strToTsvField(cell.Value.ToString());
                sb.Append($"{tsvField}\t");
            }

            // 最後の \t を削除
            sb.Remove(sb.Length - 1, 1);
            sb.Append("\r\n");
        }

        Clipboard.SetText(sb.ToString());
    }
    private void KeyDownPaste()
    {
        if (!Clipboard.ContainsText())
        {
            return;
        }

        var cellRange = guideGrid.SelectedCells.Cast<DataGridViewCell>();
        int selectedRowCount = cellRange.Select(c => c.RowIndex).Distinct().Count();
        int selectedColumnCount = cellRange.Select(c => c.ColumnIndex).Distinct().Count();
        bool isSingleCell = selectedRowCount == 1 && selectedColumnCount == 1;

        string s = Clipboard.GetText(TextDataFormat.UnicodeText);
        string[][] fields = [..IOHelper.ReadTsvRecord(s)];
        
        int fieldRowCount = fields.Length;
        int fieldColumnCount = fields[0].Length;
        bool isSingleField = fieldRowCount == 1 && fieldColumnCount == 1;

        // tsv のサイズが 1x1 だった場合は、選択セル全てに同じ値を張り付け
        // 選択セルが 1x1 だった場合は、選択セルを起点に tsv のサイズの範囲に張り付け
        // それら以外で tsv と選択セルとでサイズが違ったら処理を中断
        if (!isSingleCell && !isSingleField)
        {
            if (selectedRowCount != fieldRowCount || selectedColumnCount != fieldColumnCount)
            {
                MessageBox.Show(this, "You can't paste this here because the Copy area and paste area aren't the same size.", "Paste Faild!");
                return;
            }
        }

        if (isSingleCell && !isSingleField)
        {
            int startRowIndex = guideGrid.CurrentCell.RowIndex;
            int startColumnIndex = guideGrid.CurrentCell.ColumnIndex;
            int endRowIndex = Math.Min(startRowIndex + fieldRowCount - 1, guideGrid.RowCount - 1);
            int endColumnIndex = Math.Min(startColumnIndex + fieldColumnCount - 1, guideGrid.ColumnCount - 1);

            for (int rowIndex = startRowIndex; rowIndex <= endRowIndex; rowIndex++)
            {
                for (int columnIndex = startColumnIndex; columnIndex <= endColumnIndex; columnIndex++)
                {
                    guideGrid[columnIndex, rowIndex].Selected = true;
                }
            }
        }

        var rowsGroup = guideGrid.SelectedCells.Cast<DataGridViewCell>()
                                               .GroupBy(c => c.RowIndex)
                                               .OrderBy(g => g.Key);
        int fieldRowIndex = 0;
        foreach (var rowGroup in rowsGroup)
        {
            var cells = rowGroup.OrderBy(c => c.ColumnIndex);
            int fieldColumnIndex = 0;
            foreach (var cell in cells)
            {
                if (!cell.ReadOnly)
                {
                    cell.Value = isSingleField ? fields[0][0] : fields[fieldRowIndex][fieldColumnIndex];
                }

                fieldColumnIndex++;
            }

            fieldRowIndex++;
        }
    }
    private void KeyDownCopyFromUpperCell()
    {
        int selectedCount = guideGrid.GetCellCount(DataGridViewElementStates.Selected);
        if (selectedCount != 1)
        {
            return;
        }

        DataGridViewCell cell = guideGrid.SelectedCells[0];
        if (cell.RowIndex <= 0)
        {
            return;
        }

        cell.Value = guideGrid[cell.ColumnIndex, cell.RowIndex - 1].Value;
    }

}
