namespace View
{
    partial class ProductForm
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
            dgvProduct = new DataGridView();
            btn_Reset = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnRefresh = new Button();
            btnSave = new Button();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblUnitPrice = new Label();
            txtUnitPrice = new TextBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).BeginInit();
            SuspendLayout();
            // 
            // dgvProduct
            // 
            dgvProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduct.Location = new Point(114, 198);
            dgvProduct.Name = "dgvProduct";
            dgvProduct.Size = new Size(488, 150);
            dgvProduct.TabIndex = 19;
            // 
            // btn_Reset
            // 
            btn_Reset.Location = new Point(509, 35);
            btn_Reset.Name = "btn_Reset";
            btn_Reset.Size = new Size(93, 23);
            btn_Reset.TabIndex = 14;
            btn_Reset.Text = "Reset Counter";
            btn_Reset.UseVisualStyleBackColor = true;
            btn_Reset.Click += btn_Reset_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(415, 35);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(322, 35);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(114, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(218, 35);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(116, 87);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(32, 15);
            lblTitle.TabIndex = 20;
            lblTitle.Text = "Title:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(218, 84);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(384, 23);
            txtTitle.TabIndex = 21;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(114, 129);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(61, 15);
            lblUnitPrice.TabIndex = 22;
            lblUnitPrice.Text = "Unit Price:";
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(218, 125);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(384, 23);
            txtUnitPrice.TabIndex = 23;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(116, 166);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(56, 15);
            lblQuantity.TabIndex = 24;
            lblQuantity.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(218, 164);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(384, 23);
            txtQuantity.TabIndex = 25;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(671, 79);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(92, 23);
            btnBack.TabIndex = 26;
            btnBack.Text = "Back To Main";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(txtQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(txtUnitPrice);
            Controls.Add(lblUnitPrice);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(dgvProduct);
            Controls.Add(btn_Reset);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnRefresh);
            Controls.Add(btnSave);
            Name = "ProductForm";
            Text = "ProductForm";
            ((System.ComponentModel.ISupportInitialize)dgvProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProduct;
        private Button btn_Reset;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnRefresh;
        private Button btnSave;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblUnitPrice;
        private TextBox txtUnitPrice;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Button btnBack;
    }
}