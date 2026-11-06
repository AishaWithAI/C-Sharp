using System;
using System.Drawing;
using System.Windows.Forms;

namespace FourAssignments
{
    public class VehicleForm : Form
    {
        TextBox txtName = new(), txtAge = new(), txtDays = new(), txtExperience = new();
        ComboBox cboVehicle = new(), cboInsurance = new();
        Label lblResult = new();

        public VehicleForm()
        {
            Text = "Vehicle Rental Management System";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(630, 600);
            Ui.AddTitle(this, "Vehicle Rental Management System");
            int y = 75;
            Ui.AddLabel(this, "Customer Name:", 35, y); txtName = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Age:", 35, y); txtAge = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Rental Days:", 35, y); txtDays = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Driving Experience (years):", 35, y); txtExperience = Ui.AddTextBox(this, 220, y); y += 45;
            Ui.AddLabel(this, "Vehicle Type:", 35, y); cboVehicle = Ui.AddCombo(this, 220, y, "Economy", "SUV", "Luxury"); y += 45;
            Ui.AddLabel(this, "Insurance:", 35, y); cboInsurance = Ui.AddCombo(this, 220, y, "No", "Yes"); y += 45;
            Ui.AddButton(this, "Calculate", 35, y, Calculate);
            Ui.AddButton(this, "Clear", 165, y, ClearForm);
            Ui.AddButton(this, "Exit", 295, y, Close);
            lblResult = Ui.AddResult(this, y + 55);
        }

        void Calculate()
        {
            string name = txtName.Text.Trim();
            if (name == "") { Ui.Error("Enter customer name."); return; }
            if (!int.TryParse(txtAge.Text, out int age) || age < 18 || age > 80) { Ui.Error("Age must be between 18 and 80."); return; }
            if (!int.TryParse(txtDays.Text, out int days) || days < 1 || days > 30) { Ui.Error("Rental days must be between 1 and 30."); return; }
            if (!int.TryParse(txtExperience.Text, out int experience) || experience < 0) { Ui.Error("Driving experience must be zero or more."); return; }
            if (age < 21) { Ui.Error("Customer must be at least 21 years old."); return; }
            if (experience < 1) { Ui.Error("At least one year of driving experience is required."); return; }
            if (cboVehicle.Text == "Luxury" && (age < 25 || experience < 3)) { Ui.Error("Luxury vehicle requires age 25+ and at least 3 years of experience."); return; }

            decimal rate = cboVehicle.Text == "Economy" ? 35m : cboVehicle.Text == "SUV" ? 60m : 100m;
            decimal basic = rate * days;
            decimal discount = basic * (days >= 14 ? 0.10m : days >= 7 ? 0.05m : 0m);
            decimal insurance = cboInsurance.Text == "Yes" ? 15m * days : 0m;
            decimal youngSurcharge = age >= 21 && age <= 24 ? (basic - discount) * 0.10m : 0m;
            decimal total = basic - discount + insurance + youngSurcharge;

            lblResult.Text = $"Rental approved: {name}\nVehicle: {cboVehicle.Text} | Days: {days}\nBasic rental cost: {basic:C2}\nDiscount: {discount:C2}\nInsurance fee: {insurance:C2}\nYoung driver surcharge: {youngSurcharge:C2}\nTOTAL: {total:C2}";
        }

        void ClearForm()
        {
            txtName.Clear(); txtAge.Clear(); txtDays.Clear(); txtExperience.Clear();
            cboVehicle.SelectedIndex = 0; cboInsurance.SelectedIndex = 0; lblResult.Text = "";
        }
    }
}
