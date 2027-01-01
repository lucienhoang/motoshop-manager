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
using System.Diagnostics;

namespace MotoShop.GUI
{
    public partial class NewInvoiceForm : Form
    {

        private readonly BindingList<InvoiceLine> _lines = new();
        private List<CatalogItem> _catalog = new();
        private CatalogItem? _selectedItem;
        private readonly ListBox _suggestions = new() { Visible = false, Font = new Font("Segoe UI", 16F) };
        public NewInvoiceForm()
        {
            InitializeComponent();
            Theme.Apply(this, btnSave);
            SetupGrid();
            _lines.ListChanged += (_, _) => UpdateTotal();
            UpdateTotal();
            SetupCatalog();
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

        private void ButtonAddLine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phụ tùng hoặc tiền công.");
                txtItemName.Focus();
                return;
            }

            _lines.Add(new InvoiceLine
            {
                CatalogItemId = _selectedItem?.Id,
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

            try
            {
                InvoicePdf.Create(invoice);
                InvoicePrinter.Print(InvoicePdf.CreateImages(invoice));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã lưu hóa đơn số {invoice.Id} nhưng không in được: {ex.Message}");
            }

            txtPlate.Clear();
            txtCustomer.Clear();
            _lines.Clear();
            txtPlate.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_suggestions.Visible)
            {
                int last = _suggestions.Items.Count - 1;
                if (keyData == Keys.Down) { _suggestions.SelectedIndex = Math.Min(_suggestions.SelectedIndex + 1, last); return true; }
                if (keyData == Keys.Up) { _suggestions.SelectedIndex = Math.Max(_suggestions.SelectedIndex - 1, 0); return true; }
                if (keyData == Keys.Escape) { _suggestions.Hide(); return true; }
                if (keyData == Keys.Enter && _suggestions.SelectedIndex >= 0) { PickSuggestion(); return true; }
            }

            if (keyData == Keys.Delete && dgvLines.Focused)
            {
                btnRemoveLine.PerformClick();
                return true;
            }

            if (keyData == Keys.F9)
            {
                btnSave.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SetupCatalog()
        {
            try
            {
                _catalog = new CatalogService().GetActive();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh mục: " + ex.Message);
            }

            _suggestions.Location = new Point(txtItemName.Left, txtItemName.Bottom);
            _suggestions.Width = txtItemName.Width;
            _suggestions.DisplayMember = nameof(CatalogItem.Name);
            Controls.Add(_suggestions);

            txtItemName.TextChanged += (_, _) => { FillPrice(); ShowSuggestions(); };
            txtItemName.Leave += (_, _) => { if (!_suggestions.Focused) _suggestions.Hide(); };
            _suggestions.Leave += (_, _) => _suggestions.Hide();
            _suggestions.Click += (_, _) => PickSuggestion();
        }

        private void ShowSuggestions()
        {
            string text = txtItemName.Text.Trim();
            var matches = _catalog
                .Where(item => text != "" && item.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase))
                .Take(5)
                .ToList();

            _suggestions.Items.Clear();
            foreach (var item in matches) _suggestions.Items.Add(item);

            _suggestions.Height = matches.Count * _suggestions.ItemHeight + 6;
            _suggestions.Visible = matches.Count > 0;
            _suggestions.BringToFront();
        }

        private void PickSuggestion()
        {
            if (_suggestions.SelectedItem is not CatalogItem item) return;

            txtItemName.Text = item.Name;
            _suggestions.Hide();
            numQuantity.Focus();
            numQuantity.Select(0, numQuantity.Text.Length);
        }

        private void FillPrice()
        {
            var match = _catalog.FirstOrDefault(item => string.Equals(
                item.Name, txtItemName.Text.Trim(), StringComparison.CurrentCultureIgnoreCase));

            if (match != null)
                numPrice.Value = match.SuggestedPrice;
            else if (_selectedItem != null)
                numPrice.Value = 0;

            _selectedItem = match;
        }
    }
}
