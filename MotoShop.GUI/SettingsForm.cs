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
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            btnCatalog.Click += (_, _) =>
            {
                using var form = new CatalogForm();
                form.ShowDialog(this);
            };
            Theme.Apply(this, btnSave);
            Load += (_, _) => ShowInfo();
            btnSave.Click += (_, _) => SaveInfo();
        }

        private void ShowInfo()
        {
            try
            {
                var info = new ShopInfoService().Get();
                txtName.Text = info.Name;
                txtAddress.Text = info.Address;
                txtPhone.Text = info.Phone;
                txtMessage.Text = info.ThankYouMessage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được thông tin tiệm: " + ex.Message);
            }
        }

        private void SaveInfo()
        {
            var info = new ShopInfo
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                ThankYouMessage = txtMessage.Text.Trim()
            };

            try
            {
                MessageBox.Show(new ShopInfoService().Save(info) ?? "Đã lưu thông tin tiệm.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được: " + ex.Message);
            }
        }
    }
}
