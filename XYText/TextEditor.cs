using pk3DS.Core;
using pk3DS.Core.CTR;
using System.Text;

namespace XYText;

public partial class TextEditor : Form
{
    GARCFile GARC { get; set; }
    GameConfig GameConfig { get; set; }
    string[][] GameTextStrings { get; set; }
    //string[][] UneditedGameTextStrings { get; set; }
    int Entry { get; set; } = -1;
    //string[][] Files { get; set; }

    static bool LoadingNewGARC { get; set; } = false;
    static bool DataChanged { get; set; } = false;

    public TextEditor()
    {
        DragEnter += TE_DragEnter;
        DragDrop += TE_DragDrop;
        InitializeComponent();

        GameConfig = new(GameVersion.XY);
        /*files = infiles;
        Mode = mode;
        for (int i = 0; i < files.Length; i++)
            CB_Entry.Items.Add(i.ToString());
        CB_Entry.SelectedIndex = 0;
        dgv.EditMode = DataGridViewEditMode.EditOnEnter;*/
    }

    private void TE_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
            e.Effect = DragDropEffects.Copy;
    }

    private void TE_DragDrop(object? sender, DragEventArgs e)
    {
        if (GARC != null && DataChanged && WinFormsUtil.Prompt(MessageBoxButtons.YesNo, "Save All Current Text?") == DialogResult.Yes)
        {
            B_Save_Click(sender, e);
        }

        LoadingNewGARC = true;
        string[] path = (string[])e.Data.GetData(DataFormats.FileDrop);

        // Unwrap garc
        GARC = new(new(File.ReadAllBytes(path[0])), path[0]);
        GameTextStrings = GARC.Files.Select(file => new TextFile(GameConfig, file, false).Lines).ToArray();

        InitTextEditor(path[0]);
        LoadingNewGARC = false;
    }

    void InitTextEditor(string path)
    {
        TB_Path.Text = path;
        CB_Entry.Items.Clear();

        // Add all the valid entries.
        for (int i = 0; i < GameTextStrings.Length; i++)
            CB_Entry.Items.Add(i.ToString());

        // Enable Text Line Editing Interface
        CB_Entry.Enabled = true;
        B_SaveText.Enabled = true;
        B_AddLine.Enabled = B_RemoveLine.Enabled = true;
        CB_Entry.SelectedIndex = 0;

        // Enable Dumping All Text
        //menu_Tools.Enabled = true;
    }

    //private readonly string[][]? files;
    //private readonly string? Mode;
    //private int entry = -1;

    // IO
    private void B_Export_Click(object sender, EventArgs e)
    {
        if (GameTextStrings.Length == 0)
            return;
        var Dump = new SaveFileDialog { Filter = "Text File|*.txt" };
        var sdr = Dump.ShowDialog();
        if (sdr != DialogResult.OK)
            return;
        bool newline = WinFormsUtil.Prompt(MessageBoxButtons.YesNo, "Remove newline formatting codes? (\\n,\\r,\\c)", "Removing newline formatting will make it more readable but will prevent any importing of that dump.") == DialogResult.Yes;
        bool lineNums = WinFormsUtil.Prompt(MessageBoxButtons.YesNo, "Add line numbers?", "Adding line numbers will make it more readable but will prevent any importing of that dump.") == DialogResult.Yes;
        string path = Dump.FileName;
        ExportTextFile(path, newline, lineNums, GameTextStrings);
    }

    private void B_Import_Click(object sender, EventArgs e)
    {
        if (GameTextStrings.Length == 0)
            return;
        var Dump = new OpenFileDialog { Filter = "Text File|*.txt" };
        var odr = Dump.ShowDialog();
        if (odr != DialogResult.OK)
            return;
        string path = Dump.FileName;

        if (!ImportTextFile(path))
            return;

        // Reload the form with the new data.
        ChangeEntry(null, null);
        WinFormsUtil.Alert("Imported Text from Input Path:", path);
    }

    public static void ExportTextFile(string fileName, bool newline, bool lineNums, string[][] fileData)
    {
        using var ms = new MemoryStream();
        ms.Write([0xFF, 0xFE], 0, 2); // Write Unicode BOM
        using (var tw = new StreamWriter(ms, new UnicodeEncoding()))
        {
            for (int i = 0; i < fileData.Length; i++)
            {
                // Get Strings for the File
                string[] data = fileData[i];
                // Append the File Header
                tw.WriteLine("~~~~~~~~~~~~~~~");
                tw.WriteLine("Text File : " + i);
                tw.WriteLine("~~~~~~~~~~~~~~~");
                // Write the String to the File
                if (data == null) continue;
                for (int j = 0; j < data.Length; j++)
                {
                    string line = data[j];
                    tw.Write(lineNums ? $"{j}: " : "");
                    tw.WriteLine(
                        newline
                        ? line.Replace("\\n\\n", " ")
                            .Replace("\\n", " ")
                            .Replace("\\c", "")
                            .Replace("\\r", "")
                            .Replace("\\\\", "\\")
                            .Replace("\\[", "[")
                        : line);
                }
            }
        }
        File.WriteAllBytes(fileName, ms.ToArray());
    }

    private bool ImportTextFile(string fileName)
    {
        string[] fileText = File.ReadAllLines(fileName, Encoding.Unicode);
        string[][] textLines = new string[GameTextStrings.Length][];
        int ctr = 0;
        bool newlineFormatting = false;
        // Loop through all files
        for (int i = 0; i < fileText.Length; i++)
        {
            string line = fileText[i];
            if (line != "~~~~~~~~~~~~~~~")
                continue;
            string[] brokenLine = fileText[i++ + 1].Split([" : "], StringSplitOptions.None);
            if (brokenLine.Length != 2)
            { WinFormsUtil.Error($"Invalid Line @ {i}, expected Text File : {ctr}"); return false; }
            int file = WinFormsUtil.ToInt32(brokenLine[1]);
            if (file != ctr)
            { WinFormsUtil.Error($"Invalid Line @ {i}, expected Text File : {ctr}"); return false; }
            i += 2; // Skip over the other header line
            List<string> Lines = [];
            while (i < fileText.Length && fileText[i] != "~~~~~~~~~~~~~~~")
            {
                Lines.Add(fileText[i]);
                newlineFormatting |= fileText[i].Contains("\\n"); // Check if any line wasn't stripped of ingame formatting codes for human readability.
                i++;
            }
            i--;
            textLines[ctr++] = [.. Lines];
        }

        // Error Check
        if (ctr != GameTextStrings.Length)
        {
            WinFormsUtil.Error("The amount of Text Files in the input file does not match the required for the text file.",
                $"Received: {ctr}, Expected: {GameTextStrings.Length}"); return false;
        }
        if (!newlineFormatting)
        {
            WinFormsUtil.Error("The input Text Files do not have the ingame newline formatting codes (\\n,\\r,\\c).",
                "When exporting text, do not remove newline formatting."); return false;
        }

        // All Text Lines received. Store all back.
        for (int i = 0; i < GameTextStrings.Length; i++)
        {
            try { GameTextStrings[i] = textLines[i]; }
            catch (Exception e) { WinFormsUtil.Error($"The input Text File (# {i}) failed to convert:", e.ToString()); return false; }
        }

        return true;
    }

    private void ChangeEntry(object sender, EventArgs e)
    {
        // Save All the old text
        if (Entry > -1 && !LoadingNewGARC)
        {
            try
            {
                string[] tempText = GameTextStrings[Entry];
                GameTextStrings[Entry] = GetCurrentDGLines();

                if (!tempText.SequenceEqual(GameTextStrings[Entry]))
                    DataChanged = true;
            }
            catch (Exception ex) { WinFormsUtil.Error(ex.ToString()); }
        }

        // Reset
        Entry = CB_Entry.SelectedIndex;
        SetStringsDataGridView(GameTextStrings[Entry]);
    }

    // Main Handling
    private void SetStringsDataGridView(string[] textArray)
    {
        // Clear the datagrid row content to remove all text lines.
        dgv.Rows.Clear();
        // Clear the header columns, these are repopulated every time.
        dgv.Columns.Clear();
        if (textArray == null || textArray.Length == 0)
            return;
        // Reset settings and columns.
        dgv.AllowUserToResizeColumns = false;
        DataGridViewColumn dgvLine = new DataGridViewTextBoxColumn
        {
            HeaderText = "Line",
            DisplayIndex = 0,
            Width = 32,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };
        dgvLine.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        var dgvText = new DataGridViewTextBoxColumn
        {
            HeaderText = "Text",
            DisplayIndex = 1,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        };

        dgv.Columns.Add(dgvLine);
        dgv.Columns.Add(dgvText);
        dgv.Rows.Add(textArray.Length);

        // Add the text lines into their cells.
        for (int i = 0; i < textArray.Length; i++)
        {
            dgv.Rows[i].Cells[0].Value = i;
            dgv.Rows[i].Cells[1].Value = textArray[i];
        }
    }

    private string[] GetCurrentDGLines()
    {
        // Get Line Count
        string[] lines = new string[dgv.RowCount];
        for (int i = 0; i < dgv.RowCount; i++)
            lines[i] = (string)dgv.Rows[i].Cells[1].Value;
        return lines;
    }
    // Meta Usage
    private void B_AddLine_Click(object sender, EventArgs e)
    {
        int currentRow = 0;
        try { currentRow = dgv.CurrentRow.Index; }
        catch {
			dgv.AllowUserToResizeColumns = false;
			DataGridViewColumn dgvLine = new DataGridViewTextBoxColumn
			{
				HeaderText = "Line",
				DisplayIndex = 0,
				Width = 32,
				ReadOnly = true,
				SortMode = DataGridViewColumnSortMode.NotSortable,
			};
			dgvLine.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

			var dgvText = new DataGridViewTextBoxColumn
			{
				HeaderText = "Text",
				DisplayIndex = 1,
				SortMode = DataGridViewColumnSortMode.NotSortable,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
			};

			dgv.Columns.Add(dgvLine);
			dgv.Columns.Add(dgvText);
			dgv.Rows.Add();
			dgv.Rows[0].Cells[0].Value = "0";
			return;
		}

        if (currentRow < dgv.Rows.Count)
        {
            if (ModifierKeys != Keys.Control)
            {
                if (WinFormsUtil.Prompt(MessageBoxButtons.YesNo, "Inserting in between rows will shift all subsequent lines.", "Continue?") != DialogResult.Yes)
                    return;
            }
            // Insert new Row after current row.
            dgv.Rows.Insert(currentRow + 1);
        }

        for (int i = 0; i < dgv.Rows.Count; i++)
            dgv.Rows[i].Cells[0].Value = i.ToString();
    }

    private void B_RemoveLine_Click(object sender, EventArgs e)
    {
        int currentRow = dgv.CurrentRow.Index;
        if (currentRow < dgv.Rows.Count - 1)
        {
            if (ModifierKeys != Keys.Control && DialogResult.Yes != WinFormsUtil.Prompt(MessageBoxButtons.YesNo, "Deleting a row above other lines will shift all subsequent lines.", "Continue?"))
                return;
        }
        dgv.Rows.RemoveAt(currentRow);

        // Resequence the Index Value column
        for (int i = 0; i < dgv.Rows.Count; i++)
            dgv.Rows[i].Cells[0].Value = i.ToString();
    }

    private void TextEditor_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (GARC != null && DataChanged && WinFormsUtil.Prompt(MessageBoxButtons.YesNo, "Save All Current Text?") == DialogResult.Yes)
        {
            B_Save_Click(sender, e);
        }
    }

    private void B_Save_Click(object sender, EventArgs e)
    {
        dgv.EndEdit();

        if (Entry > -1) GameTextStrings[Entry] = GetCurrentDGLines();
        GARC.Files = TryWriteText(GameTextStrings);
        GARC.Save();

        WinFormsUtil.Alert("Saved!");
        DataChanged = false;
    }

    private byte[][] TryWriteText(string[][] textStrings)
    {
        byte[][] data = new byte[textStrings.Length][];
        var errata = new List<string>();
        for (int i = 0; i < data.Length; i++)
        {
            try
            {
                data[i] = TextFile.GetBytes(GameConfig, textStrings[i]);
            }
            catch (Exception ex)
            {
                errata.Add($"File {i:000} | {ex.Message}");
                // revert changes
                data[i] = GARC.GetFile(i);
            }
        }
        if (errata.Count == 0)
            return data;

        string[] options =
        [
            "Cancel: Discard all changes",
            "Yes: Save changes, dump errata/failed text",
            "No: Save changes, don't dump errata/failed text",
        ];
        var dr = WinFormsUtil.Prompt(
            MessageBoxButtons.YesNoCancel,
            "Errors found while attempting to save text." + Environment.NewLine + "Example: " + errata[0],
            string.Join(Environment.NewLine, options));

        if (dr == DialogResult.Cancel)
            return GARC.Files; // discard
        if (dr == DialogResult.No)
            return data;

        const string txt_errata = "text_errata.txt";
        const string txt_failed = "text_failed.txt";
        File.WriteAllLines(txt_errata, errata);
        ExportTextFile(txt_failed, true, true, textStrings);

        WinFormsUtil.Alert("Saved text files to path: " + Application.StartupPath,
            txt_errata + Environment.NewLine + txt_failed);

        return data;
    }
}