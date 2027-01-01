namespace MotoShop.GUI
{
    partial class InvoiceListForm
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
            chkByDate = new CheckBox();
            dtpDate = new DateTimePicker();
            btnSearch = new Button();
            dgvInvoices = new DataGridView();
            dgvLines = new DataGridView();
            btnReprint = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.DialogResult = DialogResult.Cancel;
            btnBack.Location = new Point(720, 530);
            btnBack.Margin = new Padding(4, 3, 4, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 50);
            btnBack.TabIndex = 0;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 25);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 1;
            label1.Text = "Biển số";
            // 
            // txtPlate
            // 
            txtPlate.Location = new Point(100, 20);
            txtPlate.Name = "txtPlate";
            txtPlate.Size = new Size(200, 29);
            txtPlate.TabIndex = 2;
            // 
            // chkByDate
            // 
            chkByDate.AutoSize = true;
            chkByDate.Location = new Point(320, 22);
            chkByDate.Name = "chkByDate";
            chkByDate.Size = new Size(101, 25);
            chkByDate.TabIndex = 3;
            chkByDate.Text = "Theo ngày";
            chkByDate.UseVisualStyleBackColor = true;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(450, 20);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(160, 29);
            dtpDate.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(640, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 45);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvInvoices
            // 
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoices.Location = new Point(20, 70);
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.Size = new Size(860, 260);
            dgvInvoices.TabIndex = 6;
            // 
            // dgvLines
            // 
            dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLines.Location = new Point(20, 355);
            dgvLines.Name = "dgvLines";
            dgvLines.Size = new Size(860, 170);
            dgvLines.TabIndex = 7;
            // 
            // btnReprint
            // 
            btnReprint.Location = new Point(20, 530);
            btnReprint.Name = "btnReprint";
            btnReprint.Size = new Size(160, 50);
            btnReprint.TabIndex = 8;
            btnReprint.Text = "In lại";
            btnReprint.UseVisualStyleBackColor = true;
            // 
            // InvoiceListForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(900, 600);
            Controls.Add(btnReprint);
            Controls.Add(dgvLines);
            Controls.Add(dgvInvoices);
            Controls.Add(btnSearch);
            Controls.Add(dtpDate);
            Controls.Add(chkByDate);
            Controls.Add(txtPlate);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "InvoiceListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Danh sách hóa đơn";
            Load += InvoiceListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label label1;
        private TextBox txtPlate;
        private CheckBox chkByDate;
        private DateTimePicker dtpDate;
        private Button btnSearch;
        private DataGridView dgvInvoices;
        private DataGridView dgvLines;
        private Button btnReprint;
    }
}