namespace MotoShop.GUI;

partial class HomeForm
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
        btnNewInvoice = new Button();
        btnInvoiceList = new Button();
        btnDashboard = new Button();
        lblTodayRevenue = new Label();
        lblTodayCount = new Label();
        btnSettings = new Button();
        SuspendLayout();
        // 
        // btnNewInvoice
        // 
        btnNewInvoice.Location = new Point(40, 100);
        btnNewInvoice.Name = "btnNewInvoice";
        btnNewInvoice.Size = new Size(220, 130);
        btnNewInvoice.TabIndex = 0;
        btnNewInvoice.Text = "Tạo hóa đơn";
        btnNewInvoice.UseVisualStyleBackColor = true;
        btnNewInvoice.Click += btnNewInvoice_Click;
        // 
        // btnInvoiceList
        // 
        btnInvoiceList.Location = new Point(290, 100);
        btnInvoiceList.Name = "btnInvoiceList";
        btnInvoiceList.Size = new Size(220, 130);
        btnInvoiceList.TabIndex = 1;
        btnInvoiceList.Text = "Danh sách hóa đơn";
        btnInvoiceList.UseVisualStyleBackColor = true;
        btnInvoiceList.Click += btnInvoiceList_Click;
        // 
        // btnDashboard
        // 
        btnDashboard.Location = new Point(540, 100);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(220, 130);
        btnDashboard.TabIndex = 2;
        btnDashboard.Text = "Thống kê";
        btnDashboard.UseVisualStyleBackColor = true;
        btnDashboard.Click += btnDashboard_Click;
        // 
        // lblTodayRevenue
        // 
        lblTodayRevenue.AutoSize = true;
        lblTodayRevenue.Location = new Point(40, 290);
        lblTodayRevenue.Name = "lblTodayRevenue";
        lblTodayRevenue.Size = new Size(214, 25);
        lblTodayRevenue.TabIndex = 3;
        lblTodayRevenue.Text = "Doanh thu hôm nay: 0 đ";
        // 
        // lblTodayCount
        // 
        lblTodayCount.AutoSize = true;
        lblTodayCount.Location = new Point(40, 340);
        lblTodayCount.Name = "lblTodayCount";
        lblTodayCount.Size = new Size(205, 25);
        lblTodayCount.TabIndex = 4;
        lblTodayCount.Text = "Số hóa đơn hôm nay: 0";
        // 
        // btnSettings
        // 
        btnSettings.Location = new Point(580, 360);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(180, 60);
        btnSettings.TabIndex = 5;
        btnSettings.Text = "Cài đặt";
        btnSettings.UseVisualStyleBackColor = true;
        // 
        // HomeForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImageLayout = ImageLayout.Center;
        ClientSize = new Size(800, 450);
        Controls.Add(btnSettings);
        Controls.Add(lblTodayCount);
        Controls.Add(lblTodayRevenue);
        Controls.Add(btnDashboard);
        Controls.Add(btnInvoiceList);
        Controls.Add(btnNewInvoice);
        Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(5);
        MaximizeBox = false;
        Name = "HomeForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý cửa hàng xe máy";
        Load += HomeForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnNewInvoice;
    private Button btnInvoiceList;
    private Button btnDashboard;
    private Label lblTodayRevenue;
    private Label lblTodayCount;
    private Button btnSettings;
}
