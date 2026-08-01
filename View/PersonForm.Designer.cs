namespace View
{
    partial class PersonForm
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
            btnSave = new Button();
            btnRefresh = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btn_Reset = new Button();
            label1 = new Label();
            label2 = new Label();
            txtFName = new TextBox();
            txtLName = new TextBox();
            dgvPerson = new DataGridView();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPerson).BeginInit();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(217, 26);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(113, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(321, 26);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(411, 26);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btn_Reset
            // 
            btn_Reset.Location = new Point(502, 26);
            btn_Reset.Name = "btn_Reset";
            btn_Reset.Size = new Size(99, 23);
            btn_Reset.TabIndex = 4;
            btn_Reset.Text = "Reset Counter";
            btn_Reset.UseVisualStyleBackColor = true;
            btn_Reset.Click += btn_Reset_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(113, 88);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 5;
            label1.Text = "First Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 136);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 6;
            label2.Text = "Surname: ";
            // 
            // txtFName
            // 
            txtFName.Location = new Point(190, 85);
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(411, 23);
            txtFName.TabIndex = 7;
            // 
            // txtLName
            // 
            txtLName.Location = new Point(190, 133);
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(411, 23);
            txtLName.TabIndex = 8;
            // 
            // dgvPerson
            // 
            dgvPerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerson.Location = new Point(113, 189);
            dgvPerson.Name = "dgvPerson";
            dgvPerson.Size = new Size(488, 150);
            dgvPerson.TabIndex = 9;
            dgvPerson.CellClick += dgvPerson_CellClick;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(667, 59);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(92, 23);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back To Main";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // PersonForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(dgvPerson);
            Controls.Add(txtLName);
            Controls.Add(txtFName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_Reset);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnRefresh);
            Controls.Add(btnSave);
            Name = "PersonForm";
            Text = "PersonForm";
            ((System.ComponentModel.ISupportInitialize)dgvPerson).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Button btnRefresh;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btn_Reset;
        private Label label1;
        private Label label2;
        private TextBox txtFName;
        private TextBox txtLName;
        private DataGridView dgvPerson;
        private Button btnBack;
    }
}