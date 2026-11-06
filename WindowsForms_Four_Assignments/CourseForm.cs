using System;
using System.Drawing;
using System.Windows.Forms;

namespace FourAssignments
{
    public class CourseForm : Form
    {
        TextBox txtName = new(), txtId = new(), txtCourses = new();
        ComboBox cboYear = new();
        CheckBox chkAccommodation = new(), chkTransport = new();
        Label lblResult = new();

        public CourseForm()
        {
            Text = "Course Registration Fee System";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(630, 600);
            Ui.AddTitle(this, "Course Registration Fee System");
            int y = 75;
            Ui.AddLabel(this, "Student Name:", 35, y); txtName = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Student ID:", 35, y); txtId = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Number of Courses:", 35, y); txtCourses = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Study Level:", 35, y); cboYear = Ui.AddCombo(this, 220, y, "Year 1", "Year 2", "Year 3", "Year 4"); y += 45;
            chkAccommodation.Text = "Accommodation (+$120)";
            chkAccommodation.AutoSize = true; chkAccommodation.Location = new Point(220, y); Controls.Add(chkAccommodation); y += 35;
            chkTransport.Text = "Transport (+$50)";
            chkTransport.AutoSize = true; chkTransport.Location = new Point(220, y); Controls.Add(chkTransport); y += 45;
            Ui.AddButton(this, "Calculate", 35, y, Calculate);
            Ui.AddButton(this, "Clear", 165, y, ClearForm);
            Ui.AddButton(this, "Exit", 295, y, Close);
            lblResult = Ui.AddResult(this, y + 55);
        }

        void Calculate()
        {
            string name = txtName.Text.Trim();
            string id = txtId.Text.Trim();
            if (name == "") { Ui.Error("Enter student name."); return; }
            if (id == "") { Ui.Error("Enter student ID."); return; }
            if (!int.TryParse(txtCourses.Text, out int courses) || courses < 1 || courses > 8) { Ui.Error("Courses must be between 1 and 8."); return; }

            decimal feePerCourse = cboYear.SelectedIndex switch
            {
                0 => 40m,
                1 => 45m,
                2 => 50m,
                _ => 55m
            };
            decimal tuition = courses * feePerCourse;
            decimal accommodation = chkAccommodation.Checked ? 120m : 0m;
            decimal transport = chkTransport.Checked ? 50m : 0m;
            decimal discountRate = courses >= 6 ? 0.10m : 0m;
            if (courses >= 5 && chkAccommodation.Checked && chkTransport.Checked)
                discountRate += 0.05m;
            decimal discount = tuition * discountRate;
            decimal total = tuition + accommodation + transport - discount;

            lblResult.Text = $"Registration summary: {name} (ID: {id})\nStudy level: {cboYear.Text} | Courses: {courses}\nTuition: {tuition:C2}\nAccommodation: {accommodation:C2}\nTransport: {transport:C2}\nDiscount: {discount:C2}\nFINAL FEE: {total:C2}";
        }

        void ClearForm()
        {
            txtName.Clear(); txtId.Clear(); txtCourses.Clear();
            cboYear.SelectedIndex = 0; chkAccommodation.Checked = false; chkTransport.Checked = false;
            lblResult.Text = "";
        }
    }
}
