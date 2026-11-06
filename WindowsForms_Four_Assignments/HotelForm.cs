using System;
using System.Drawing;
using System.Windows.Forms;

namespace FourAssignments
{
    public class HotelForm : Form
    {
        TextBox txtName = new(), txtAge = new(), txtNights = new(), txtGuests = new();
        ComboBox cboRoom = new();
        CheckBox chkBreakfast = new();
        Label lblResult = new();

        public HotelForm()
        {
            Text = "Hotel Booking System";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(600, 570);
            Ui.AddTitle(this, "Hotel Booking System");
            int y = 75;
            Ui.AddLabel(this, "Guest Name:", 35, y); txtName = Ui.AddTextBox(this, 190, y); y += 45;
            Ui.AddLabel(this, "Guest Age:", 35, y); txtAge = Ui.AddTextBox(this, 190, y); y += 45;
            Ui.AddLabel(this, "Number of Nights:", 35, y); txtNights = Ui.AddTextBox(this, 190, y); y += 45;
            Ui.AddLabel(this, "Number of Guests:", 35, y); txtGuests = Ui.AddTextBox(this, 190, y); y += 45;
            Ui.AddLabel(this, "Room Type:", 35, y);
            cboRoom = Ui.AddCombo(this, 190, y, "Standard", "Normal", "Hight"); y += 45;
            chkBreakfast.Text = "Breakfast ($10 per guest/night)";
            chkBreakfast.AutoSize = true; chkBreakfast.Location = new Point(190, y); Controls.Add(chkBreakfast); y += 45;
            Ui.AddButton(this, "Calculate", 35, y, Calculate);
            Ui.AddButton(this, "Clear", 165, y, ClearForm);
            Ui.AddButton(this, "Exit", 295, y, Close);
            lblResult = Ui.AddResult(this, y + 55);
        }

        void Calculate()
        {
            string name = txtName.Text.Trim();
            if (name == "") { Ui.Error("Enter guest name."); return; }
            if (!int.TryParse(txtAge.Text, out int age) || age < 18 || age > 90) { Ui.Error("Age must be between 18 and 90."); return; }
            if (!int.TryParse(txtNights.Text, out int nights) || nights < 1 || nights > 30) { Ui.Error("Nights must be between 1 and 30."); return; }
            if (!int.TryParse(txtGuests.Text, out int guests) || guests < 1 || guests > 6) { Ui.Error("Guests must be between 1 and 6."); return; }

            // The handout's rate table and capacity names do not match exactly.
            // Here: Standard = 2 guests, Normal = 4 guests, Hight = 6 guests.
            int maxGuests = cboRoom.Text == "Standard" ? 2 : cboRoom.Text == "Normal" ? 4 : 6;
            if (guests > maxGuests) { Ui.Error($"{cboRoom.Text} room allows up to {maxGuests} guest(s)."); return; }

            decimal rate = cboRoom.Text == "Standard" ? 50m : cboRoom.Text == "Normal" ? 80m : 130m;
            decimal basic = rate * nights;
            decimal discountRate = nights >= 10 ? 0.12m : nights >= 5 ? 0.05m : 0m;
            decimal discount = basic * discountRate;
            decimal breakfast = chkBreakfast.Checked ? 10m * guests * nights : 0m;
            decimal subtotal = basic - discount + breakfast;
            decimal service = guests > 4 ? subtotal * 0.05m : 0m;
            decimal seniorDiscount = age >= 60 ? (basic - discount) * 0.05m : 0m;
            decimal total = subtotal + service - seniorDiscount;
            lblResult.Text = $"Booking approved: {name}\nRoom: {cboRoom.Text} | Nights: {nights} | Guests: {guests}\nRoom cost: {basic:C2}\nNight discount: {discount:C2}\nBreakfast: {breakfast:C2}\nService surcharge: {service:C2}\nSenior discount: {seniorDiscount:C2}\nTOTAL: {total:C2}";
        }

        void ClearForm()
        {
            txtName.Clear(); txtAge.Clear(); txtNights.Clear(); txtGuests.Clear();
            cboRoom.SelectedIndex = 0; chkBreakfast.Checked = false; lblResult.Text = "";
        }
    }
}
