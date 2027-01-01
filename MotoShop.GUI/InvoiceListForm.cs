using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Forms;
using MotoShop.BLL;
using MotoShop.DTO;

namespace MotoShop.GUI
{
    public partial class InvoiceListForm : Form
    {
        public InvoiceListForm()
        {
            InitializeComponent();
            Theme.Apply(this, btnSearch);

            SetupGrid(dgvInvoices);
            AddColumn(dgvInvoices, "Số HĐ", nameof(Invoice.Id));
            AddColumn(dgvInvoices, "Ngày", nameof(Invoice.CreatedAt), "dd/MM/yyyy HH:mm");
            AddColumn(dgvInvoices, "Biển số", nameof(Invoice.PlateNumber));
            AddColumn(dgvInvoices, "Khách", nameof(Invoice.CustomerName));
            AddColumn(dgvInvoices, "Tổng tiền", nameof(Invoice.Total), "N0");

            SetupGrid(dgvLines);
            AddColumn(dgvLines, "Tên", nameof(InvoiceLine.ItemName));
            AddColumn(dgvLines, "Số lượng", nameof(InvoiceLine.Quantity));
            AddColumn(dgvLines, "Đơn giá", nameof(InvoiceLine.UnitPrice), "N0");

            dtpDate.Enabled = false;
            chkByDate.CheckedChanged += (_, _) => dtpDate.Enabled = chkByDate.Checked;
            btnSearch.Click += (_, _) => LoadInvoices();
            btnReprint.Click += (_, _) => Reprint();
            dgvInvoices.SelectionChanged += (_, _) => ShowLines();
            Load += (_, _) => LoadInvoices();
        }

        private Invoice? Selected => dgvInvoices.CurrentRow?.DataBoundItem as Invoice;

        private static void SetupGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void AddColumn(DataGridView grid, string header, string property, string format = "")
        {
            var column = new DataGridViewTextBoxColumn { HeaderText = header, DataPropertyName = property };
            column.DefaultCellStyle.Format = format;
            grid.Columns.Add(column);
        }

        private void LoadInvoices()
        {
            try
            {
                DateTime? date = chkByDate.Checked ? dtpDate.Value : null;
                dgvInvoices.DataSource = new InvoiceService().Search(txtPlate.Text, date);
                ShowLines();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách: " + ex.Message);
            }
        }

        private void ShowLines() => dgvLines.DataSource = Selected?.Lines;

        private void Reprint()
        {
            if (Selected is not Invoice invoice)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn.");
                return;
            }

            try
            {
                InvoicePdf.Create(invoice);
                InvoicePrinter.Print(InvoicePdf.CreateImages(invoice));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không in được: " + ex.Message);
            }
        }

        private void InvoiceListForm_Load(object? sender, EventArgs e)
        {

        }
    }
}
