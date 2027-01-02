namespace MotoShop.GUI
{
    partial class SettingsForm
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
            label2 = new Label();
            txtAddress = new TextBox();
            label3 = new Label();
            txtPhone = new TextBox();
            label4 = new Label();
            txtMessage = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            btnCatalog = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 40);
            label1.Name = "label1";
            label1.Size = new Size(83, 25);
            label1.TabIndex = 0;
            label1.Text = "Tên tiệm";
            // 
            // txtName
            // 
            txtName.Location = new Point(240, 37);
            txtName.Name = "txtName";
            txtName.Size = new Size(520, 32);
            txtName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 110);
            label2.Name = "label2";
            label2.Size = new Size(70, 25);
            label2.TabIndex = 2;
            label2.Text = "Địa chỉ";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(240, 107);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(520, 32);
            txtAddress.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 180);
            label3.Name = "label3";
            label3.Size = new Size(123, 25);
            label3.TabIndex = 4;
            label3.Text = "Số điện thoại";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(240, 177);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(520, 32);
            txtPhone.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 250);
            label4.Name = "label4";
            label4.Size = new Size(82, 25);
            label4.TabIndex = 6;
            label4.Text = "Lời chúc";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(240, 247);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(520, 32);
            txtMessage.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(420, 350);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 60);
            btnSave.TabIndex = 8;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.DialogResult = DialogResult.Cancel;
            btnBack.Location = new Point(600, 350);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 60);
            btnBack.TabIndex = 9;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnCatalog
            // 
            btnCatalog.Location = new Point(40, 350);
            btnCatalog.Name = "btnCatalog";
            btnCatalog.Size = new Size(260, 60);
            btnCatalog.TabIndex = 10;
            btnCatalog.Text = "Quản lý danh mục";
            btnCatalog.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCatalog);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(txtMessage);
            Controls.Add(label4);
            Controls.Add(txtPhone);
            Controls.Add(label3);
            Controls.Add(txtAddress);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 5, 4, 5);
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cài đặt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtAddress;
        private Label label3;
        private TextBox txtPhone;
        private Label label4;
        private TextBox txtMessage;
        private Button btnSave;
        private Button btnBack;
        private Button btnCatalog;
    }
}