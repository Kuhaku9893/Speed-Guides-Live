using System;
using System.Windows.Forms;

namespace LiveSplit.SpeedGuidesLive;

public class TextBoxColumnEx : DataGridViewTextBoxColumn
{
    public TextBoxColumnEx()
    {
        this.CellTemplate = new TextBoxCellEx();
    }
}
public class TextBoxCellEx : DataGridViewTextBoxCell
{
    public override Type EditType => typeof(TextBoxEditingControlEx);
}
public class TextBoxEditingControlEx : DataGridViewTextBoxEditingControl
{
    private int? _shiftStartIndex;
    private int _prevSelectionStart;
    private int _prevSelectionEnd;

    private static bool IsArrowKey(Keys key)
    {
        return key is Keys.Left or Keys.Right or Keys.Up or Keys.Down;
    }

    /// <summary>
    /// 編集モード時に矢印キーで隣のセルに移動するのを防ぐ
    /// </summary>
    /// <param name="keyData"></param>
    /// <param name="dataGridViewWantsInputKey"></param>
    /// <returns></returns>
    public override bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
    {
        Keys keyCode = keyData & Keys.KeyCode;

        // 矢印キーは常に TextBox 側で処理する
        if (IsArrowKey(keyCode))
        {
            return true;
        }
        
        return base.EditingControlWantsInputKey(keyData, dataGridViewWantsInputKey);
    }

    /// <summary>
    /// 先頭行で Shift+↑ or 最終行で Shift+↓ での範囲選択
    /// </summary>
    /// <param name="e"></param>
    protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs e)
    {
        if (!IsArrowKey(e.KeyCode))
        {
            base.OnPreviewKeyDown(e);
            return;
        }

        // Shift + 矢印キーだったら現在のカーソル位置を記憶
        // 記憶済みだったらそのままの内容で記憶を継続
        // Shift なしの矢印キーだったら記憶を消去
        if (e.Shift)
        {
            _shiftStartIndex ??= SelectionStart;
        }
        else
        {
            _shiftStartIndex = null;
        }

        int caretIndex = MonitorCaretIndex();
        int currentLine = GetLineFromCharIndex(caretIndex);
        int lastLine = GetLineFromCharIndex(TextLength);

        // 最終行で↑キー入力すると先頭に移動
        if (currentLine <= 0 && e.KeyCode == Keys.Up)
        {
            SelectionStart  = 0;
            SelectionLength = _shiftStartIndex is null ? 0 : _shiftStartIndex.Value;
            e.IsInputKey = true;
        }

        // 最終行で↓キー入力すると末尾に移動
        if (currentLine == lastLine && e.KeyCode == Keys.Down)
        {
            SelectionStart  = _shiftStartIndex is null ? TextLength : _shiftStartIndex.Value;
            SelectionLength = _shiftStartIndex is null ? 0 : TextLength - _shiftStartIndex.Value;
            e.IsInputKey = true;
        }

        base.OnPreviewKeyDown(e);
    }
    private int MonitorCaretIndex()
    {
        int start = SelectionStart;
        int end = start + SelectionLength;

        int caretIndex = end;
        if (start == end)
        {
            _prevSelectionStart = start;
            _prevSelectionEnd = end;
            return caretIndex;
        }

        if (start != _prevSelectionStart && end == _prevSelectionEnd)
        {
            caretIndex = start;
        }

        _prevSelectionStart = start;
        _prevSelectionEnd = end;
        return caretIndex;
    }
}

public partial class DataGridViewEx : DataGridView
{
    public DataGridViewEx()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 編集中の行の高さを一時的に増やす
    /// </summary>
    /// <param name="e"></param>
    protected override void OnCellBeginEdit(DataGridViewCellCancelEventArgs e)
    {
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        var row = Rows[e.RowIndex];
        row.Height = Math.Min(row.Height + 100, Height);

        base.OnCellBeginEdit(e);
    }
    protected override void OnCellEndEdit(DataGridViewCellEventArgs e)
    {
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;

        base.OnCellEndEdit(e);
    }

    /// <summary>
    /// 編集中のショートカットキー
    /// </summary>
    /// <param name="msg"></param>
    /// <param name="keyData"></param>
    /// <returns></returns>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is (Keys.Control | Keys.Enter))
        {
            KeyDownSameValueIntoSelectedRange();
        }
        
        return base.ProcessCmdKey(ref msg, keyData);
    }
    private void KeyDownSameValueIntoSelectedRange()
    {
        if (!IsCurrentCellInEditMode)
        {
            return;
        }

        EndEdit();

        object value = CurrentCell.Value;
        foreach (DataGridViewCell cell in SelectedCells)
        {
            if (cell.ReadOnly)
            {
                continue;
            }

            cell.Value = value;
        }
    }
}
