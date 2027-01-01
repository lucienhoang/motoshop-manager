namespace MotoShop.GUI
{
    partial class NewInvoiceForm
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
            btnBack = new Button();
            label1 = new Label();
            txtPlate = new TextBox();
            label2 = new Label();
            txtCustomer = new TextBox();
            label3 = new Label();
            txtItemName = new TextBox();
            label4 = new Label();
            numQuantity = new NumericUpDown();
            label5 = new Label();
            numPrice = new NumericUpDown();
            btnAddLine = new Button();
            dgvLines = new DataGridView();
            btnRemoveLine = new Button();
            lblTotal = new Label();
            lblTotalWords = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.DialogResult = DialogResult.Cancel;
            btnBack.Location = new Point(720, 530);
            btnBack.Margin = new Padding(4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 50);
            btnBack.TabIndex = 0;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 1;
            label1.Text = "Biển số";
            // 
            // txtPlate
            // 
            txtPlate.Location = new Point(20, 50);
            txtPlate.Name = "txtPlate";
            txtPlate.Size = new Size(200, 29);
            txtPlate.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(240, 20);
            label2.Name = "label2";
            label2.Size = new Size(78, 21);
            label2.TabIndex = 3;
            label2.Text = "Tên khách";
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(240, 50);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(300, 29);
            txtCustomer.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 100);
            label3.Name = "label3";
            label3.Size = new Size(148, 21);
            label3.TabIndex = 5;
            label3.Text = "Tên phụ tùng / công";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(20, 130);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(320, 29);
            txtItemName.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(360, 100);
            label4.Name = "label4";
            label4.Size = new Size(73, 21);
            label4.TabIndex = 7;
            label4.Text = "Số lượng";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(360, 130);
            numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(100, 29);
            numQuantity.TabIndex = 8;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(480, 100);
            label5.Name = "label5";
            label5.Size = new Size(88, 21);
            label5.TabIndex = 9;
            label5.Text = "Đơn giá (đ)";
            // 
            // numPrice
            // 
            numPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numPrice.Location = new Point(480, 130);
            numPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(180, 29);
            numPrice.TabIndex = 10;
            numPrice.ThousandsSeparator = true;
            numPrice.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // btnAddLine
            // 
            btnAddLine.Location = new Point(680, 122);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(200, 45);
            btnAddLine.TabIndex = 11;
            btnAddLine.Text = "Thêm dòng";
            btnAddLine.UseVisualStyleBackColor = true;
            btnAddLine.Click += ButtonAddLine_Click;
            // 
            // dgvLines
            // 
            dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLines.Location = new Point(20, 190);
            dgvLines.Name = "dgvLines";
            dgvLines.RowHeadersWidth = 51;
            dgvLines.Size = new Size(860, 270);
            dgvLines.TabIndex = 12;
            // 
            // btnRemoveLine
            // 
            btnRemoveLine.Location = new Point(20, 530);
            btnRemoveLine.Name = "btnRemoveLine";
            btnRemoveLine.Size = new Size(160, 50);
            btnRemoveLine.TabIndex = 13;
            btnRemoveLine.Text = "Xóa dòng (Del)";
            btnRemoveLine.UseVisualStyleBackColor = true;
            btnRemoveLine.Click += btnRemoveLine_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(20, 462);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 30);
            lblTotal.TabIndex = 14;
            lblTotal.Click += label6_Click;
            // 
            // lblTotalWords
            // 
            lblTotalWords.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalWords.Location = new Point(20, 498);
            lblTotalWords.Name = "lblTotalWords";
            lblTotalWords.Size = new Size(860, 28);
            lblTotalWords.TabIndex = 15;
            lblTotalWords.Click += lblTotalWords_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(500, 530);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 50);
            btnSave.TabIndex = 16;
            btnSave.Text = "Lưu và In (F9)";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // NewInvoiceForm
            // 
            AcceptButton = btnAddLine;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(900, 600);
            Controls.Add(btnSave);
            Controls.Add(lblTotalWords);
            Controls.Add(lblTotal);
            Controls.Add(btnRemoveLine);
            Controls.Add(dgvLines);
            Controls.Add(btnAddLine);
            Controls.Add(numPrice);
            Controls.Add(label5);
            Controls.Add(numQuantity);
            Controls.Add(label4);
            Controls.Add(txtItemName);
            Controls.Add(label3);
            Controls.Add(txtCustomer);
            Controls.Add(label2);
            Controls.Add(txtPlate);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "NewInvoiceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo hóa đơn";
            Load += NewInvoiceForm_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label label1;
        private TextBox txtPlate;
        private Label label2;
        private TextBox txtCustomer;
        private Label label3;
        private TextBox txtItemName;
        private Label label4;
        private NumericUpDown numQuantity;
        private Label label5;
        private NumericUpDown numPrice;
        private Button btnAddLine;
        private DataGridView dgvLines;
        private Button btnRemoveLine;
        private Label lblTotal;
        private Label lblTotalWords;
        private Button btnSave;
    }
}