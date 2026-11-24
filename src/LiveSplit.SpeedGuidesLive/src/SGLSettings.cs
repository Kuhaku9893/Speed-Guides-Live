using LiveSplit.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace LiveSplit.SpeedGuidesLive;

public partial class SGLSettings : UserControl
{
    private static Size s_startingSize = new(469, 265);
    public static Size StartingSize { get { return s_startingSize; } }

    private readonly SGLComponent m_component = null;

    public String Path { get; set; }

    private SGLGuideEditor m_editorWindow = null;

    private string m_fontName = "Consolas";
    private int m_fontSize = 12;

    private Font m_guideFont = null;

    // 本家と違うことを分かりやすくするために、背景色の初期値を本家と変えておく
    private Color m_backgroundColor = Color.FromArgb(0, 0, 24);
    private Color m_textColor = Color.FromArgb(255, 255, 255);

    private Point m_windowPos = new(20, 20);
    private Size m_windowSize = new(StartingSize.Width, StartingSize.Height);

    private string m_activeSplitTxtOutputPath = "";

    public Font GuideFont { get { return m_guideFont; } }
    public delegate void FontChangedEventHandler(Font font);
    public FontChangedEventHandler FontChangedEvent { get; set; }

    public Color BackgroundColor { get { return m_backgroundColor; } }
    public Color TextColor { get { return m_textColor; } }
    public bool LockWindowSize { get; private set; } = false;

    public delegate void ColorChangedEventHandler(Color color);
    public ColorChangedEventHandler BackgroundColorChangedEvent { get; set; }
    public ColorChangedEventHandler TextColorChangedEvent { get; set; }

    public delegate void LockWindowSizeStateChangedEventHandler(bool isLock);
    public LockWindowSizeStateChangedEventHandler LockWindowSizeStateChangedEvent { get; set; }

    public Point WindowPos { get { return m_windowPos; } set { m_windowPos = value; } }
    public Size WindowSize { get { return m_windowSize; } set { m_windowSize = value; } }

    public string ActiveSplitTxtOutputPath { get { return m_activeSplitTxtOutputPath; } }

    // Debug
    public delegate void DebugCenterEventHandler();
    public DebugCenterEventHandler DebugCenterEvent { get; set; }
    public delegate void DebugResizeEventHandler();
    public DebugResizeEventHandler DebugResizeEvent { get; set; }

    private const string versionLink = "https://github.com/Kuhaku9893/Speed-Guides-Live";
    private const string autherLink = "https://soushinsoujin989.blogspot.com/";
    private const string issueLink = "https://soushinsoujin989.blogspot.com/2021/08/livesplit_76.html";

    // オリジナル版との互換性のために tsv にも対応するけど、この改造版では csv を優先
    // 拡張子の指定が txt の場合は csv として入力・出力するが、拡張子は txt
    private const string DIALOG_FILTER = "comma-separated files (*.csv)|*.csv|speed guides live files (*.sgl)|*.sgl|tab-separated files (*.tsv)|*.tsv|txt files (*.txt)|*.txt";

    public SGLSettings(SGLComponent component)
    {
        m_component = component;
        m_guideFont = new Font(m_fontName, (float)m_fontSize);

        //Init setting to default values
        InitializeComponent();

        fontComboBox.Items.Clear();
        foreach (FontFamily font in System.Drawing.FontFamily.Families)
        {
            fontComboBox.Items.Add(font.Name);
        }
        fontComboBox.SelectedItem = m_fontName;
        fontSizeNumeric.Value = m_fontSize;

        backgroundColorButton.BackColor = m_backgroundColor;
        textColorButton.BackColor = m_textColor;
        lockWindowSizeCheckBox.Checked = LockWindowSize;

        Load += Settings_Load;
        try
        {
            if(null != TopLevelControl)
                ((Form)TopLevelControl).FormClosing += OnClosing;
        }
        catch (Exception)
        {

        }

        SGLGuideWindow.WindowCreatedEvent += OnSGLGuideWindowCreated;
        SGLGuideWindow.WindowClosedEvent += OnSGLGuideWindowClosed;
    }

    private void OnClosing(object sender, FormClosingEventArgs e)
    {
        SGLGuideWindow.WindowCreatedEvent += OnSGLGuideWindowCreated;
        SGLGuideWindow.WindowClosedEvent += OnSGLGuideWindowClosed;
    }

    private void Settings_Load(object sender, EventArgs e)
    {
        labelVersionText.Text = SGLFactory.VersionString;
        linkLabel1.Text = $"({autherLink})";
        UpdateActiveSplitTextComponents();
    }

    public System.Xml.XmlNode GetSettings(System.Xml.XmlDocument document)
    {
        var settingsNode = document.CreateElement("Settings");
        settingsNode.AppendChild(ToElement(document, "Version", SGLFactory.VersionString));
        settingsNode.AppendChild(ToElement(document, "FontName", m_fontName));
        settingsNode.AppendChild(ToElement(document, "FontSize", m_fontSize));

        settingsNode.AppendChild(ToElement(document, "BGColor.R", m_backgroundColor.R));
        settingsNode.AppendChild(ToElement(document, "BGColor.G", m_backgroundColor.G));
        settingsNode.AppendChild(ToElement(document, "BGColor.B", m_backgroundColor.B));
        settingsNode.AppendChild(ToElement(document, "TXTColor.R", m_textColor.R));
        settingsNode.AppendChild(ToElement(document, "TXTColor.G", m_textColor.G));
        settingsNode.AppendChild(ToElement(document, "TXTColor.B", m_textColor.B));
        settingsNode.AppendChild(ToElement(document, "LockWindowSize", LockWindowSize));

        if (activeSplitTextCheckBox.Checked)
        {
            settingsNode.AppendChild(ToElement(document, "ActiveSplitTxtPath", m_activeSplitTxtOutputPath));
        }
        else
        {
            settingsNode.AppendChild(ToElement(document, "ActiveSplitTxtPath", ""));
        }

        settingsNode.AppendChild(ToElement(document, "WindowPos.X", m_windowPos.X));
        settingsNode.AppendChild(ToElement(document, "WindowPos.Y", m_windowPos.Y));
        settingsNode.AppendChild(ToElement(document, "WindowSize.Width", m_windowSize.Width));
        settingsNode.AppendChild(ToElement(document, "WindowSize.Height", m_windowSize.Height));

        return settingsNode;
    }

    public void SetSettings(System.Xml.XmlNode settings)
    {
        Version version = Version.Parse(settings["Version"].InnerText);

        fontComboBox.SelectedItem = m_fontName = settings["FontName"] != null ? settings["FontName"].InnerText : m_fontName;
        fontSizeNumeric.Value =  m_fontSize = settings["FontSize"] != null ? int.Parse(settings["FontSize"].InnerText) : m_fontSize;
        UpdateFont();

        int bgColorR = settings["BGColor.R"] != null ? int.Parse(settings["BGColor.R"].InnerText) : m_backgroundColor.R;
        int bgColorG = settings["BGColor.G"] != null ? int.Parse(settings["BGColor.G"].InnerText) : m_backgroundColor.G;
        int bgColorB = settings["BGColor.B"] != null ? int.Parse(settings["BGColor.B"].InnerText) : m_backgroundColor.B;
        backgroundColorButton.BackColor = m_backgroundColor = Color.FromArgb(bgColorR, bgColorG, bgColorB);

        int txtColorR = settings["TXTColor.R"] != null ? int.Parse(settings["TXTColor.R"].InnerText) : m_textColor.R;
        int txtColorG = settings["TXTColor.G"] != null ? int.Parse(settings["TXTColor.G"].InnerText) : m_textColor.G;
        int txtColorB = settings["TXTColor.B"] != null ? int.Parse(settings["TXTColor.B"].InnerText) : m_textColor.B;
        textColorButton.BackColor = m_textColor = Color.FromArgb(txtColorR, txtColorG, txtColorB);

        lockWindowSizeCheckBox.Checked = settings["LockWindowSize"] != null ? bool.Parse(settings["LockWindowSize"].InnerText) : false;

        m_activeSplitTxtOutputPath = settings["ActiveSplitTxtPath"] != null ? settings["ActiveSplitTxtPath"].InnerText : "";

        int windowPosX = settings["WindowPos.X"] != null ? int.Parse(settings["WindowPos.X"].InnerText) : m_windowPos.X;
        int windowPosY = settings["WindowPos.Y"] != null ? int.Parse(settings["WindowPos.Y"].InnerText) : m_windowPos.Y;
        m_windowPos = new Point(windowPosX, windowPosY);
        
        int windowSizeWidth = settings["WindowSize.Width"] != null ? int.Parse(settings["WindowSize.Width"].InnerText) : m_windowSize.Width;
        int windowSizeHeight = settings["WindowSize.Height"] != null ? int.Parse(settings["WindowSize.Height"].InnerText) : m_windowSize.Height;
        m_windowSize = new Size(windowSizeWidth, windowSizeHeight);

        activeSplitTextCheckBox.Checked = 0 != m_activeSplitTxtOutputPath.Length;
    }

    private XmlElement ToElement<T>(XmlDocument document, String name, T value)
    {
        var element = document.CreateElement(name);
        element.InnerText = value.ToString();
        return element;
    }

    private T TryGetFromXML<T>(System.Xml.XmlNode settings, string name, T defaultValue) where T : class
    {
        XmlNode node = settings[name];
        if (null == node)
            return defaultValue;
        return node.InnerText as T;
    }

    private void OnGuideEditorClosed(object sender, FormClosedEventArgs e)
    {
        m_editorWindow = null;
    }

    private void editButton_Click(object sender, EventArgs e)
    {
        if(null == m_editorWindow)
        {
            m_editorWindow = new SGLGuideEditor(m_component.State);
            m_editorWindow.Show();
            m_editorWindow.FormClosed += OnGuideEditorClosed;
        }
    }

    private void fontComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        m_fontName = fontComboBox.SelectedItem as string;
        UpdateFont();
    }

    private void fontSizeNumeric_ValueChanged(object sender, EventArgs e)
    {
        m_fontSize = (int)fontSizeNumeric.Value;
        UpdateFont();
    }

    private void UpdateFont()
    {
        m_guideFont = new Font(m_fontName, (float)m_fontSize);
        FontChangedEvent?.Invoke(m_guideFont); 
    }

    private void backgroundColorButton_Click(object sender, EventArgs e)
    {
        Button button = sender as Button;
        (bool isChanged, Color newColor) = ChangeColorOrNot(button, m_backgroundColor);

        if (isChanged)
        {
            m_backgroundColor = newColor;
            BackgroundColorChangedEvent?.Invoke(m_backgroundColor);
        }
    }

    private void textColorButton_Click(object sender, EventArgs e)
    {
        Button button = sender as Button;
        (bool isChanged, Color newColor) = ChangeColorOrNot(button, m_textColor);
        
        if (isChanged)
        {
            m_textColor = newColor;
            TextColorChangedEvent?.Invoke(m_textColor);
        }
    }

    private (bool, Color) ChangeColorOrNot(Button button, Color oldColor)
    {
        SettingsHelper.ColorButtonClick(button, this);

        Color newColor = button.BackColor;
        if (oldColor == newColor)
        {
            return (false, oldColor);
        }

        return (true, newColor);
    }

    private void lockWindowSizeCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        LockWindowSize = lockWindowSizeCheckBox.Checked;
        LockWindowSizeStateChangedEvent?.Invoke(LockWindowSize);
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(autherLink);
    }

    private void labelVersionText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(versionLink);
    }

    private void requestLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(issueLink);
    }

    private void debugCenterButton_Click(object sender, EventArgs e)
    {
        DebugCenterEvent?.Invoke(); 
    }

    private void debugResizeButton_Click(object sender, EventArgs e)
    {
        DebugResizeEvent?.Invoke(); 
    }

    private void OnSGLGuideWindowCreated()
    {
        SGLGuideWindow.GuideWindow.Move += OnSGLGuideWindowMoved;
        SGLGuideWindow.GuideWindow.SizeChanged += OnSGLGuideWindowResized;
        UpdateSGLWindowPosition();
        UpdateSGLWindowSize();
    }

    private void OnSGLGuideWindowClosed()
    {
        SGLGuideWindow.GuideWindow.Move -= OnSGLGuideWindowMoved;
        SGLGuideWindow.GuideWindow.SizeChanged -= OnSGLGuideWindowResized;
        UpdateSGLWindowPosition(true);
        UpdateSGLWindowSize(true);
    }

    private void OnSGLGuideWindowMoved(object sender, EventArgs e)
    {
        UpdateSGLWindowPosition();
    }

    private void OnSGLGuideWindowResized(object sender, EventArgs e)
    {
        UpdateSGLWindowSize();
    }

    private void UpdateSGLWindowPosition(bool clear = false)
    {
        int x = 0;
        int y = 0;
        if(!clear && null != SGLGuideWindow.GuideWindow)
        {
            x = SGLGuideWindow.GuideWindow.Location.X;
            y = SGLGuideWindow.GuideWindow.Location.Y;
        }
        debugWindowPosLabel.Text = "(" + x.ToString() + ", " + y.ToString() + ")";
    }

    private void UpdateSGLWindowSize(bool clear = false)
    {
        int width = 0;
        int height = 0;
        if (!clear && null != SGLGuideWindow.GuideWindow)
        {
            width = SGLGuideWindow.GuideWindow.ClientSize.Width;
            height = SGLGuideWindow.GuideWindow.ClientSize.Height;
        }
        debugWindowSizeLabel.Text = "(" + width.ToString() + ", " + height.ToString() + ")";
    }

    private void UpdateActiveSplitTextComponents()
    {
        activeSplitTextDesc.Visible = !activeSplitTextCheckBox.Checked;
        activeSplitTextPath.Visible = activeSplitTextCheckBox.Checked;
        activeSplitTextPathBtn.Visible = activeSplitTextCheckBox.Checked;

        activeSplitTextPath.Text = m_activeSplitTxtOutputPath;
    }

    private void activeSplitTextCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        UpdateActiveSplitTextComponents();
    }

    private void activeSplitTextPathBtn_Click(object sender, EventArgs e)
    {
        SaveFileDialog dlg = new();
        if(DialogResult.OK == dlg.ShowDialog(this))
        {
            m_activeSplitTxtOutputPath = dlg.FileName;
            string ext = System.IO.Path.GetExtension(m_activeSplitTxtOutputPath);
            if (0 == ext.Length)
            {
                m_activeSplitTxtOutputPath += ".txt";
            }
            else if (ext != ".txt")
            {
                m_activeSplitTxtOutputPath.Remove(m_activeSplitTxtOutputPath.Length - ext.Length);
                m_activeSplitTxtOutputPath += ".txt";
            }
            UpdateActiveSplitTextComponents();
        }
        dlg.Dispose();
    }

    private void activeSplitTextPath_TextChanged(object sender, EventArgs e)
    {
        m_activeSplitTxtOutputPath = activeSplitTextPath.Text;
    }

    private void makeSGLfileBackUpAndSave(Guide guide)
    {
        string existingFileName = Guide.SplitsPathToGuidePath(m_component.State.Run.FilePath);
        string backupFileName = System.IO.Path.GetDirectoryName(m_component.State.Run.FilePath) + "/" + System.IO.Path.GetFileNameWithoutExtension(m_component.State.Run.FilePath) + ".backup.sgl";
        if (!File.Exists(existingFileName))
        {
            guide.Save(m_component.State.Run.FilePath);
        }

        try
        {
            File.Copy(existingFileName, backupFileName, true);
            guide.Save(m_component.State.Run.FilePath);
            System.Windows.Forms.MessageBox.Show(this, "We saved a backup of your old guide file at:\n\n\"" + backupFileName + "\"", "Guide succesfully imported");
        }
        catch (Exception)
        {
            throw;
        }
    }
    private void spreadsheetImport_Click(object sender, EventArgs e)
	{
        try
        {
            using OpenFileDialog openFileDialog = new();
            openFileDialog.Filter = DIALOG_FILTER;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string filePath = openFileDialog.FileName;
            string fileExtension = System.IO.Path.GetExtension(filePath);

            Guide guide = m_component.Guide;
            if (null == guide)
            {
                return;
            }

            if (fileExtension == ".sgl")
            {
                guide = Guide.Load(filePath);
                makeSGLfileBackUpAndSave(guide);
                return;
            }

            bool isTsv = fileExtension == ".tsv";
            Func<Stream, IEnumerable<string[]>> ReadRecord;
            ReadRecord = isTsv ? IOHelper.ReadTsvRecord : IOHelper.ReadCsvRecord;

            // Copy all of the possible splits...
            //  We do this just in case we have more than one split of the same name
            List<Guide.Split> remainingSplits = [.. guide.Splits];
            bool isPhase = false;
            Stream fs = openFileDialog.OpenFile();
            foreach (string[] record in ReadRecord(fs))
            {
                if (record.Length <= 1)
                {
                    if (record[0].Equals("#Phases"))
                    {
                        isPhase = true;
                    }
                    
                    continue;
                }

                string name = record[0];
                string note = record[1];

                if (isPhase)
                {
                    for (int i = 0; i < guide.Phases.Count; ++i)
                    {
                        if (guide.Phases[i].Name == name)
                        {
                            guide.Phases[i].Note = note;
                        }
                    }
                }
                else
                {
                    // Look for the first split with this name
                    for (int i = 0; i < remainingSplits.Count; ++i)
                    {
                        if (remainingSplits[i].Name == name)
                        {
                            remainingSplits[i].Note = note;
                            remainingSplits.RemoveAt(i);
                            break;
                        }
                    }
                }
            }

            makeSGLfileBackUpAndSave(guide);
        }
        catch (Exception exception) 
        {
            System.Windows.Forms.MessageBox.Show(this, "Failed to import file: " + exception.Message, "Import Failed!");
        }
    }

    private void AppendSplitList(StringBuilder sb, Func<string, string, string> BuildRecord, string header, List<Guide.Split> splits)
    {
        sb.AppendLine("#Guides");
        for (int i = 0; i < splits.Count; ++i)
        {
            string name = splits[i].Name;
            string note = splits[i].Note;
            string addline = BuildRecord(name, note);
            if (string.IsNullOrEmpty(addline))
            {
                return;
            }

            sb.AppendLine(addline);
        }
    }
    private void spreadsheetExport_Click(object sender, EventArgs e)
    {
        try
        {
            using SaveFileDialog dlg = new();
            dlg.Filter = DIALOG_FILTER;
            if (DialogResult.OK != dlg.ShowDialog(this))
            {
                return;
            }

            string filePath = dlg.FileName;
            string fileExtension = System.IO.Path.GetExtension(filePath);

            if (fileExtension == ".sgl")
            {
                m_component.Guide.Save(filePath);
                return;
            }

            bool isTsv = fileExtension == ".tsv";
            Func<string, string, string> BuildRecord;
            BuildRecord = isTsv ? IOHelper.BuildTsvRecord : IOHelper.BuildCsvRecord;

            StringBuilder outputFile = new();
            Guide guide = m_component.Guide;
            if (null != guide)
            {
                AppendSplitList(outputFile, BuildRecord, "#Guides", guide.Splits);
                outputFile.AppendLine("");
                AppendSplitList(outputFile, BuildRecord, "#Phases", [..guide.Phases]);
            }

            if (!File.Exists(filePath))
            {
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(filePath)))
                    return;
            }

            try
            {
                System.IO.File.WriteAllText(filePath, outputFile.ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }
        catch (Exception exception)
        {
            System.Windows.Forms.MessageBox.Show(this, "Failed to export file: " + exception.Message, "Export Failed!");
        }
    }
}
