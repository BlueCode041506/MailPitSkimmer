namespace MailPitSkimmer
{
    partial class frmSkimmer
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbNotifications = new ListBox();
            lblNotif = new Label();
            btnClearNotif = new Button();
            lblSummary = new Label();
            btnEdit = new Button();
            btnSearch = new Button();
            lblSort = new Label();
            cbSort = new ComboBox();
            lblTag = new Label();
            cbTag = new ComboBox();
            button1 = new Button();
            rtbSummary = new RichTextBox();
            SuspendLayout();
            // 
            // lbNotifications
            // 
            lbNotifications.FormattingEnabled = true;
            lbNotifications.Location = new Point(12, 46);
            lbNotifications.Name = "lbNotifications";
            lbNotifications.Size = new Size(150, 364);
            lbNotifications.TabIndex = 0;
            // 
            // lblNotif
            // 
            lblNotif.AutoSize = true;
            lblNotif.Location = new Point(12, 12);
            lblNotif.Name = "lblNotif";
            lblNotif.Size = new Size(85, 20);
            lblNotif.TabIndex = 1;
            lblNotif.Text = "Nofications";
            // 
            // btnClearNotif
            // 
            btnClearNotif.Location = new Point(12, 416);
            btnClearNotif.Name = "btnClearNotif";
            btnClearNotif.Size = new Size(94, 29);
            btnClearNotif.TabIndex = 2;
            btnClearNotif.Text = "Clear";
            btnClearNotif.UseVisualStyleBackColor = true;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(219, 9);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(71, 20);
            lblSummary.TabIndex = 4;
            lblSummary.Text = "Summary";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(694, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(219, 381);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(564, 29);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(219, 416);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(125, 20);
            lblSort.TabIndex = 7;
            lblSort.Text = "Sort Summary By:";
            // 
            // cbSort
            // 
            cbSort.FormattingEnabled = true;
            cbSort.Location = new Point(350, 413);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(151, 28);
            cbSort.TabIndex = 8;
            // 
            // lblTag
            // 
            lblTag.AutoSize = true;
            lblTag.Location = new Point(516, 416);
            lblTag.Name = "lblTag";
            lblTag.Size = new Size(96, 20);
            lblTag.TabIndex = 9;
            lblTag.Text = "Tag email As:";
            // 
            // cbTag
            // 
            cbTag.FormattingEnabled = true;
            cbTag.Location = new Point(618, 413);
            cbTag.Name = "cbTag";
            cbTag.Size = new Size(165, 28);
            cbTag.TabIndex = 10;
            // 
            // button1
            // 
            button1.Location = new Point(112, 416);
            button1.Name = "button1";
            button1.Size = new Size(50, 29);
            button1.TabIndex = 11;
            button1.Text = "⚙";
            button1.UseVisualStyleBackColor = true;
            // 
            // rtbSummary
            // 
            rtbSummary.Location = new Point(219, 46);
            rtbSummary.Name = "rtbSummary";
            rtbSummary.ReadOnly = true;
            rtbSummary.Size = new Size(569, 329);
            rtbSummary.TabIndex = 12;
            rtbSummary.Text = "";
            // 
            // frmSkimmer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbSummary);
            Controls.Add(button1);
            Controls.Add(cbTag);
            Controls.Add(lblTag);
            Controls.Add(cbSort);
            Controls.Add(lblSort);
            Controls.Add(btnSearch);
            Controls.Add(btnEdit);
            Controls.Add(lblSummary);
            Controls.Add(btnClearNotif);
            Controls.Add(lblNotif);
            Controls.Add(lbNotifications);
            Name = "frmSkimmer";
            Text = "Skimmer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbNotifications;
        private Label lblNotif;
        private Button btnClearNotif;
        private Label lblSummary;
        private Button btnEdit;
        private Button btnSearch;
        private Label lblSort;
        private ComboBox cbSort;
        private Label lblTag;
        private ComboBox cbTag;
        private Button button1;
        private RichTextBox rtbSummary;
    }
}
