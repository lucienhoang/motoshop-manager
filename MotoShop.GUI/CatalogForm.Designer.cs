namespace MotoShop.GUI
{
    partial class CatalogForm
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
            components = new System.ComponentModel.Container();
            dgvItems = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtName = new TextBox();
            cboType = new ComboBox();
            numPrice = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(20, 20);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(860, 330);
            dgvItems.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 380);
            txtName.Name = "txtName";
            txtName.Size = new Size(420, 32);
            txtName.TabIndex = 2;
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(460, 380);
            cboType.Name = "cboType";
            cboType.Size = new Size(180, 33);
            cboType.TabIndex = 3;
            // 
            // numPrice
            // 
            numPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numPrice.Location = new Point(660, 380);
            numPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(220, 32);
            numPrice.TabIndex = 4;
            numPrice.ThousandsSeparator = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 450);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(180, 55);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(220, 450);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(180, 55);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Lưu sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(420, 450);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(180, 55);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.DialogResult = DialogResult.Cancel;
            btnBack.Location = new Point(700, 525);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(180, 55);
            btnBack.TabIndex = 8;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // CatalogForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(900, 600);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(numPrice);
            Controls.Add(cboType);
            Controls.Add(txtName);
            Controls.Add(dgvItems);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 5, 4, 5);
            Name = "CatalogForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Danh mục";
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvItems;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtName;
        private ComboBox cboType;
        private NumericUpDown numPrice;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnBack;
    }
}