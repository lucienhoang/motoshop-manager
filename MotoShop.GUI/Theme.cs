using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.GUI
{
    internal class Theme
    {
        private static readonly Color Primary = Color.FromArgb(25, 118, 210);

        public static void Apply(Form form, params Button[] primaryButtons)
        {
            form.BackColor = Color.White;
            Style(form);

            foreach (var button in primaryButtons)
            {
                button.BackColor = Primary;
                button.ForeColor = Color.White;
            }
        }

        private static void Style(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button button)
                {
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Primary;
                    button.BackColor = Color.White;
                    button.ForeColor = Primary;
                    button.Cursor = Cursors.Hand;
                }
                else if (control is DataGridView grid)
                {
                    grid.BackgroundColor = Color.White;
                    grid.RowHeadersVisible = false;
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);
                    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
                }

                Style(control);
            }
        }
    }
}
