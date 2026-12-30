using Microsoft.EntityFrameworkCore.Migrations.Operations;
using MotoShop.BLL;
using MotoShop.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MotoShop.GUI
{
    public partial class NewInvoiceForm : Form
    {

        private readonly BindingList<InvoiceLine> _lines = new();
        public NewInvoiceForm()
        {
            InitializeComponent();
            SetupGrid();
            _lines.ListChanged += (_, _) => UpdateTotal();
            UpdateTotal();
        }

        private void SetupGrid()
        {
            dgvLines.AutoGenerateColumns = false;
            dgvLines.ReadOnly = true;
            dgvLines.AllowUserToAddRows = false;
            dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AddColumn("Tên", nameof(InvoiceLine.ItemName));
            AddColumn("Số lượng", nameof(InvoiceLine.Quantity));
            AddColumn("Đơn giá", nameof(InvoiceLine.UnitPrice), "N0");

            dgvLines.DataSource = _lines; // Kết nối bảng dữ liệu và danh sách dữ liệu
        }

        private void AddColumn(string header, string property, string format = "")
        {
            var column = new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                DataPropertyName = property
            };
            column.DefaultCellStyle.Format = format;
            dgvLines.Columns.Add(column);
        }

        private void NewInvoiceForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phụ tùng hoặc tiền công.");
                txtItemName.Focus();
                return;
            }

            _lines.Add(new InvoiceLine
            {
                ItemName = txtItemName.Text.Trim(),
                Quantity = (int)numQuantity.Value,
                UnitPrice = numPrice.Value
            });

            txtItemName.Clear();
            numQuantity.Value = 1;
            numPrice.Value = 0;
            txtItemName.Focus();
        }

        private void UpdateTotal()
        {
            decimal total = InvoiceCalculator.GetTotal(_lines);
            lblTotal.Text = $"Tổng tiền: {total:N0} đ";
            lblTotalWords.Text = $"Bằng chữ: {VietnameseMoney.ToWords(total)}";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dgvLines.CurrentRow?.DataBoundItem is InvoiceLine line)
            {
                _lines.Remove(line);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalWords_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var invoice = new Invoice
            {
                PlateNumber = txtPlate.Text.Trim().ToUpper(),
                CustomerName = txtCustomer.Text.Trim(),
                Lines = _lines.ToList()
            };

            try
            {
                string? error = new InvoiceService().Save(invoice);
                if (error != null)
                {
                    MessageBox.Show(error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được hóa đơn: " + ex.Message);
                return;
            }

            MessageBox.Show($"Đã lưu hóa đơn số {invoice.Id}.");
            txtPlate.Clear();
            txtCustomer.Clear();
            _lines.Clear();
            txtPlate.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                btnSave.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
