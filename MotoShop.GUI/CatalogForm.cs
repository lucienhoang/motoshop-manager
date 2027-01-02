using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MotoShop.BLL;
using MotoShop.DTO;

namespace MotoShop.GUI
{
    public partial class CatalogForm : Form
    {
        private readonly CatalogService _service = new();

        public CatalogForm()
        {
            InitializeComponent();
            Theme.Apply(this, btnAdd);

            cboType.Items.AddRange(["Phụ tùng", "Tiền công"]);
            cboType.SelectedIndex = 0;

            dgvItems.AutoGenerateColumns = false;
            dgvItems.ReadOnly = true;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.MultiSelect = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Tên", nameof(CatalogItem.Name));
            AddColumn("Loại", nameof(CatalogItem.Type));
            AddColumn("Giá", nameof(CatalogItem.SuggestedPrice), "N0");

            dgvItems.CellFormatting += (_, e) =>
            {
                if (e.Value is CatalogItemType type)
                {
                    e.Value = type == CatalogItemType.Part ? "Phụ tùng" : "Tiền công";
                    e.FormattingApplied = true;
                }
            };
            dgvItems.SelectionChanged += (_, _) => ShowSelected();
            btnAdd.Click += (_, _) => SaveItem(0);
            btnUpdate.Click += (_, _) => { if (Selected is { } item) SaveItem(item.Id); };
            btnDelete.Click += (_, _) => DeleteItem();
            Load += (_, _) => LoadItems();
        }

        private CatalogItem? Selected => dgvItems.CurrentRow?.DataBoundItem as CatalogItem;

        private void AddColumn(string header, string property, string format = "")
        {
            var column = new DataGridViewTextBoxColumn { HeaderText = header, DataPropertyName = property };
            column.DefaultCellStyle.Format = format;
            dgvItems.Columns.Add(column);
        }

        private void LoadItems()
        {
            try
            {
                dgvItems.DataSource = _service.GetActive();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh mục: " + ex.Message);
            }
        }

        private void ShowSelected()
        {
            if (Selected is not { } item) return;

            txtName.Text = item.Name;
            cboType.SelectedIndex = (int)item.Type;
            numPrice.Value = item.SuggestedPrice;
        }

        private void SaveItem(int id)
        {
            var item = new CatalogItem
            {
                Id = id,
                Name = txtName.Text.Trim(),
                Type = (CatalogItemType)cboType.SelectedIndex,
                SuggestedPrice = numPrice.Value
            };

            try
            {
                string? error = _service.Save(item);
                if (error != null) MessageBox.Show(error);
                else LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được: " + ex.Message);
            }
        }

        private void DeleteItem()
        {
            if (Selected is not { } item) return;
            if (MessageBox.Show($"Xóa \"{item.Name}\"?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                _service.Hide(item);
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xóa được: " + ex.Message);
            }
        }
    }
}
