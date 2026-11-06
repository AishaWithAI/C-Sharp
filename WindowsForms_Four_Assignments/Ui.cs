using System;
using System.Drawing;
using System.Windows.Forms;

namespace FourAssignments
{
    internal static class Ui
    {
        public static void AddTitle(Form form, string title)
        {
            form.BackColor = Color.WhiteSmoke;
            var label = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 20),
                ForeColor = Color.FromArgb(35, 60, 90)
            };
            form.Controls.Add(label);
        }

        public static void AddLabel(Form form, string text, int x, int y)
        {
            form.Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y + 5),
                Font = new Font("Segoe UI", 10)
            });
        }

        public static TextBox AddTextBox(Form form, int x, int y)
        {
            var box = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(230, 28),
                Font = new Font("Segoe UI", 10)
            };
            form.Controls.Add(box);
            return box;
        }

        public static ComboBox AddCombo(Form form, int x, int y, params string[] items)
        {
            var combo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(230, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            combo.Items.AddRange(items);
            combo.SelectedIndex = 0;
            form.Controls.Add(combo);
            return combo;
        }

        public static void AddButton(Form form, string text, int x, int y, Action action)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(115, 34),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(225, 237, 250),
                FlatStyle = FlatStyle.Flat
            };
            button.Click += (s, e) => action();
            form.Controls.Add(button);
        }

        public static Label AddResult(Form form, int y)
        {
            var label = new Label
            {
                Location = new Point(30, y),
                Size = new Size(form.ClientSize.Width - 60, 160),
                Font = new Font("Consolas", 9.5f),
                ForeColor = Color.FromArgb(25, 65, 35),
                AutoSize = false
            };
            form.Controls.Add(label);
            return label;
        }

        public static void Error(string message)
        {
            MessageBox.Show(message, "Input validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
