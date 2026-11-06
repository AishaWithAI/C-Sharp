using System;
using System.Drawing;
using System.Windows.Forms;

namespace FourAssignments
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "C# Windows Forms - Four Assignments";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(560, 440);
            BackColor = Color.WhiteSmoke;

            var heading = new Label
            {
                Text = "Windows Forms Assignments",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(95, 30)
            };
            Controls.Add(heading);

            AddFormButton("1. Hotel Booking System", 100, () => new HotelForm().ShowDialog(this));
            AddFormButton("2. Flight Booking System", 160, () => new FlightForm().ShowDialog(this));
            AddFormButton("3. Vehicle Rental System", 220, () => new VehicleForm().ShowDialog(this));
            AddFormButton("4. Course Registration Fee", 280, () => new CourseForm().ShowDialog(this));

            var note = new Label
            {
                Text = "Choose an assignment to open its form.",
                AutoSize = true,
                Location = new Point(125, 355),
                ForeColor = Color.DimGray
            };
            Controls.Add(note);
        }

        private void AddFormButton(string text, int y, Action openForm)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(95, y),
                Size = new Size(350, 42),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(225, 237, 250),
                FlatStyle = FlatStyle.Flat
            };
            button.Click += (s, e) => openForm();
            Controls.Add(button);
        }
    }
}
