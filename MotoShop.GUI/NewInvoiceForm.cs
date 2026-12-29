using Microsoft.EntityFrameworkCore.Migrations.Operations;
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

            dgvLines.DataSource = _lines;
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
    }
}
