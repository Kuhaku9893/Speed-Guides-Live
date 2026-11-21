namespace LiveSplit.SpeedGuidesLive
{
    partial class SGLGuideEditor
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.saveButton = new System.Windows.Forms.Button();
            this.reloadButton = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.guideGrid = new LiveSplit.SpeedGuidesLive.DataGridViewEx();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemNote = new LiveSplit.SpeedGuidesLive.TextBoxColumnEx();
            ((System.ComponentModel.ISupportInitialize)(this.guideGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(13, 13);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(75, 23);
            this.saveButton.TabIndex = 0;
            this.saveButton.Text = "Save";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // reloadButton
            // 
            this.reloadButton.Location = new System.Drawing.Point(95, 13);
            this.reloadButton.Name = "reloadButton";
            this.reloadButton.Size = new System.Drawing.Size(75, 23);
            this.reloadButton.TabIndex = 1;
            this.reloadButton.Text = "Reload";
            this.reloadButton.UseVisualStyleBackColor = true;
            this.reloadButton.Click += new System.EventHandler(this.reloadButton_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(176, 18);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(116, 12);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Newline: Shift + Enter";
            // 
            // guideGrid
            // 
            this.guideGrid.AllowUserToAddRows = false;
            this.guideGrid.AllowUserToDeleteRows = false;
            this.guideGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guideGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.guideGrid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.guideGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.guideGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ItemName,
            this.ItemNote});
            this.guideGrid.Location = new System.Drawing.Point(0, 54);
            this.guideGrid.Name = "guideGrid";
            this.guideGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            this.guideGrid.RowTemplate.Height = 21;
            this.guideGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.guideGrid.Size = new System.Drawing.Size(800, 396);
            this.guideGrid.TabIndex = 3;
            this.guideGrid.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.guideGrid_CellBeginEdit);
            this.guideGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.guideGrid_CellEndEdit);
            this.guideGrid.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.guideGrid_CellPainting);
            this.guideGrid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.guideGrid_KeyDown);
            // 
            // ItemName
            // 
            this.ItemName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.GrayText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemName.DefaultCellStyle = dataGridViewCellStyle1;
            this.ItemName.FillWeight = 40F;
            this.ItemName.HeaderText = "Name";
            this.ItemName.MinimumWidth = 20;
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ItemName.Width = 150;
            // 
            // ItemNote
            // 
            this.ItemNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemNote.DefaultCellStyle = dataGridViewCellStyle2;
            this.ItemNote.HeaderText = "Note";
            this.ItemNote.Name = "ItemNote";
            this.ItemNote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // SGLGuideEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.guideGrid);
            this.Controls.Add(this.reloadButton);
            this.Controls.Add(this.saveButton);
            this.KeyPreview = true;
            this.Name = "SGLGuideEditor";
            this.Text = "SGLGuideEditor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SGLGuideEditor_FormClosing);
            this.Load += new System.EventHandler(this.SGLGuideEditor_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SGLGuideEditor_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.guideGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button reloadButton;
        private LiveSplit.SpeedGuidesLive.DataGridViewEx guideGrid;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private TextBoxColumnEx ItemNote;
    }
}