namespace MailPitSkimmer
{
    partial class frmEdit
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
            label1 = new Label();
            txtName = new TextBox();
            lstTargets = new ListBox();
            label2 = new Label();
            label3 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            txtKeyword = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            lstKeywords = new ListBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(201, 12);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 0;
            label1.Text = "Target Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(201, 35);
            txtName.Name = "txtName";
            txtName.Size = new Size(165, 27);
            txtName.TabIndex = 1;
            // 
            // lstTargets
            // 
            lstTargets.FormattingEnabled = true;
            lstTargets.Location = new Point(7, 34);
            lstTargets.Name = "lstTargets";
            lstTargets.Size = new Size(179, 224);
            lstTargets.TabIndex = 2;
            lstTargets.SelectedIndexChanged += lstTargets_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 9);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 3;
            label2.Text = "Targets";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(201, 65);
            label3.Name = "label3";
            label3.Size = new Size(94, 20);
            label3.TabIndex = 4;
            label3.Text = "Target Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(201, 88);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(165, 27);
            txtEmail.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(201, 118);
            label4.Name = "label4";
            label4.Size = new Size(134, 20);
            label4.TabIndex = 6;
            label4.Text = "Add/Edit Keyword:";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(201, 141);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(165, 27);
            txtKeyword.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(201, 174);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(296, 174);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(70, 29);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(191, 229);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(185, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // lstKeywords
            // 
            lstKeywords.FormattingEnabled = true;
            lstKeywords.Location = new Point(382, 35);
            lstKeywords.Name = "lstKeywords";
            lstKeywords.Size = new Size(142, 224);
            lstKeywords.TabIndex = 11;
            lstKeywords.SelectedIndexChanged += lstKeywords_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(382, 9);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 12;
            label5.Text = "Keywords";
            // 
            // frmEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 287);
            Controls.Add(label5);
            Controls.Add(lstKeywords);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtKeyword);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lstTargets);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "frmEdit";
            Text = "Edit";
            Load += frmEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private ListBox lstTargets;
        private Label label2;
        private Label label3;
        private TextBox txtEmail;
        private Label label4;
        private TextBox txtKeyword;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private ListBox lstKeywords;
        private Label label5;
    }
}