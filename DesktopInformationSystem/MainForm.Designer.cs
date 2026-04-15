namespace DesktopInformationSystem
{
    partial class MainForm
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
            btnAdd = new Button();
            label1 = new Label();
            btnViewAll = new Button();
            cmbViewGroup = new ComboBox();
            txtName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtTelephone = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            cmbRole = new ComboBox();
            dgvRecords = new DataGridView();
            txtSubject1 = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSubject2 = new TextBox();
            txtSubject3 = new TextBox();
            txtWorkingHours = new TextBox();
            label9 = new Label();
            txtSalary = new TextBox();
            label10 = new Label();
            chkboxFullTime = new CheckBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(945, 414);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add new data";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(21, 17);
            label1.Name = "label1";
            label1.Size = new Size(445, 46);
            label1.TabIndex = 1;
            label1.Text = "Desktop Information System";
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(21, 87);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(139, 29);
            btnViewAll.TabIndex = 2;
            btnViewAll.Text = "View all Records";
            btnViewAll.UseVisualStyleBackColor = true;
            // 
            // cmbViewGroup
            // 
            cmbViewGroup.FormattingEnabled = true;
            cmbViewGroup.Location = new Point(519, 88);
            cmbViewGroup.Name = "cmbViewGroup";
            cmbViewGroup.Size = new Size(176, 28);
            cmbViewGroup.TabIndex = 3;
            cmbViewGroup.Text = "View by user group";
            // 
            // txtName
            // 
            txtName.Location = new Point(945, 36);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(890, 36);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 5;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(861, 81);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 6;
            label3.Text = "Telephone";
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(945, 77);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(125, 27);
            txtTelephone.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(890, 124);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 8;
            label4.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(945, 117);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(897, 162);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 10;
            label5.Text = "Role";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(945, 159);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(125, 28);
            cmbRole.TabIndex = 11;
            // 
            // dgvRecords
            // 
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecords.GridColor = SystemColors.HighlightText;
            dgvRecords.Location = new Point(21, 122);
            dgvRecords.Name = "dgvRecords";
            dgvRecords.RowHeadersWidth = 51;
            dgvRecords.Size = new Size(674, 331);
            dgvRecords.TabIndex = 12;
            dgvRecords.CellContentClick += dgvRecords_CellContentClick;
            // 
            // txtSubject1
            // 
            txtSubject1.Location = new Point(945, 226);
            txtSubject1.Name = "txtSubject1";
            txtSubject1.Size = new Size(125, 27);
            txtSubject1.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(869, 229);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 14;
            label6.Text = "Subject 1";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(869, 267);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 15;
            label7.Text = "Subject 2";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(869, 302);
            label8.Name = "label8";
            label8.Size = new Size(70, 20);
            label8.TabIndex = 16;
            label8.Text = "Subject 3";
            // 
            // txtSubject2
            // 
            txtSubject2.Location = new Point(945, 264);
            txtSubject2.Name = "txtSubject2";
            txtSubject2.Size = new Size(125, 27);
            txtSubject2.TabIndex = 17;
            // 
            // txtSubject3
            // 
            txtSubject3.Location = new Point(945, 299);
            txtSubject3.Name = "txtSubject3";
            txtSubject3.Size = new Size(125, 27);
            txtSubject3.TabIndex = 18;
            // 
            // txtWorkingHours
            // 
            txtWorkingHours.Location = new Point(945, 335);
            txtWorkingHours.Name = "txtWorkingHours";
            txtWorkingHours.Size = new Size(125, 27);
            txtWorkingHours.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(832, 338);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 20;
            label9.Text = "Working Hours";
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(945, 193);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(125, 27);
            txtSalary.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(887, 196);
            label10.Name = "label10";
            label10.Size = new Size(49, 20);
            label10.TabIndex = 22;
            label10.Text = "Salary";
            // 
            // chkboxFullTime
            // 
            chkboxFullTime.AutoSize = true;
            chkboxFullTime.Location = new Point(954, 368);
            chkboxFullTime.Name = "chkboxFullTime";
            chkboxFullTime.Size = new Size(114, 24);
            chkboxFullTime.TabIndex = 23;
            chkboxFullTime.Text = "Is Full-Time?";
            chkboxFullTime.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(701, 133);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(701, 424);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 25;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1108, 508);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(chkboxFullTime);
            Controls.Add(label10);
            Controls.Add(txtSalary);
            Controls.Add(label9);
            Controls.Add(txtWorkingHours);
            Controls.Add(txtSubject3);
            Controls.Add(txtSubject2);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtSubject1);
            Controls.Add(dgvRecords);
            Controls.Add(cmbRole);
            Controls.Add(label5);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(txtTelephone);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(cmbViewGroup);
            Controls.Add(btnViewAll);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Label label1;
        private Button btnViewAll;
        private ComboBox cmbViewGroup;
        private TextBox txtName;
        private Label label2;
        private Label label3;
        private TextBox txtTelephone;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private ComboBox cmbRole;
        private DataGridView dgvRecords;
        private TextBox txtSubject1;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtSubject2;
        private TextBox txtSubject3;
        private TextBox txtWorkingHours;
        private Label label9;
        private TextBox txtSalary;
        private Label label10;
        private CheckBox chkboxFullTime;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
