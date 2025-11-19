namespace XYText;

partial class TextEditor
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        CB_Entry = new ComboBox();
        dgv = new DataGridView();
        B_AddLine = new Button();
        B_RemoveLine = new Button();
        B_Export = new Button();
        B_Import = new Button();
        TB_Path = new TextBox();
        B_SaveText = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        SuspendLayout();
        // 
        // CB_Entry
        // 
        CB_Entry.FormattingEnabled = true;
        CB_Entry.Location = new Point(127, 8);
        CB_Entry.Margin = new Padding(4, 3, 4, 3);
        CB_Entry.Name = "CB_Entry";
        CB_Entry.Size = new Size(93, 23);
        CB_Entry.TabIndex = 5;
        CB_Entry.SelectedIndexChanged += ChangeEntry;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgv.BackgroundColor = SystemColors.Control;
        dgv.BorderStyle = BorderStyle.Fixed3D;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv.Location = new Point(14, 70);
        dgv.Margin = new Padding(4, 3, 4, 3);
        dgv.Name = "dgv";
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgv.ShowEditingIcon = false;
        dgv.Size = new Size(712, 366);
        dgv.TabIndex = 0;
        // 
        // B_AddLine
        // 
        B_AddLine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        B_AddLine.Location = new Point(508, 37);
        B_AddLine.Margin = new Padding(4, 3, 4, 3);
        B_AddLine.Name = "B_AddLine";
        B_AddLine.Size = new Size(105, 27);
        B_AddLine.TabIndex = 6;
        B_AddLine.Text = "Add Line After";
        B_AddLine.UseVisualStyleBackColor = true;
        B_AddLine.Click += B_AddLine_Click;
        // 
        // B_RemoveLine
        // 
        B_RemoveLine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        B_RemoveLine.Location = new Point(621, 37);
        B_RemoveLine.Margin = new Padding(4, 3, 4, 3);
        B_RemoveLine.Name = "B_RemoveLine";
        B_RemoveLine.Size = new Size(105, 27);
        B_RemoveLine.TabIndex = 7;
        B_RemoveLine.Text = "Remove Line";
        B_RemoveLine.UseVisualStyleBackColor = true;
        B_RemoveLine.Click += B_RemoveLine_Click;
        // 
        // B_Export
        // 
        B_Export.Location = new Point(282, 37);
        B_Export.Margin = new Padding(4, 3, 4, 3);
        B_Export.Name = "B_Export";
        B_Export.Size = new Size(105, 27);
        B_Export.TabIndex = 8;
        B_Export.Text = "Export All (.txt)";
        B_Export.UseVisualStyleBackColor = true;
        B_Export.Click += B_Export_Click;
        // 
        // B_Import
        // 
        B_Import.Location = new Point(395, 37);
        B_Import.Margin = new Padding(4, 3, 4, 3);
        B_Import.Name = "B_Import";
        B_Import.Size = new Size(105, 27);
        B_Import.TabIndex = 10;
        B_Import.Text = "Import All (.txt)";
        B_Import.UseVisualStyleBackColor = true;
        B_Import.Click += B_Import_Click;
        // 
        // TB_Path
        // 
        TB_Path.Location = new Point(227, 8);
        TB_Path.Name = "TB_Path";
        TB_Path.ReadOnly = true;
        TB_Path.Size = new Size(499, 23);
        TB_Path.TabIndex = 11;
        // 
        // B_SaveText
        // 
        B_SaveText.Location = new Point(14, 5);
        B_SaveText.Margin = new Padding(4, 3, 4, 3);
        B_SaveText.Name = "B_SaveText";
        B_SaveText.Size = new Size(105, 27);
        B_SaveText.TabIndex = 12;
        B_SaveText.Text = "Save Text File";
        B_SaveText.UseVisualStyleBackColor = true;
        B_SaveText.Click += B_Save_Click;
        // 
        // TextEditor
        // 
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(740, 450);
        Controls.Add(B_SaveText);
        Controls.Add(TB_Path);
        Controls.Add(B_Import);
        Controls.Add(B_Export);
        Controls.Add(B_RemoveLine);
        Controls.Add(B_AddLine);
        Controls.Add(dgv);
        Controls.Add(CB_Entry);
        Margin = new Padding(4, 3, 4, 3);
        MinimumSize = new Size(464, 340);
        Name = "TextEditor";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Text Editor";
        FormClosing += TextEditor_FormClosing;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.ComboBox CB_Entry;
    private System.Windows.Forms.DataGridView dgv;
    private System.Windows.Forms.Button B_AddLine;
    private System.Windows.Forms.Button B_RemoveLine;
    private System.Windows.Forms.Button B_Export;
    private System.Windows.Forms.Button B_Import;
    private TextBox TB_Path;
    private Button B_SaveText;
}