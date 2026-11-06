using System;
using System.Drawing;
using System.Windows.Forms;

namespace FourAssignments
{
    public class FlightForm : Form
    {
        TextBox txtAge = new(), txtTickets = new(), txtBaggage = new(), txtTicketPrice = new();
        ComboBox cboClass = new();
        CheckBox chkInsurance = new();
        Label lblResult = new();

        public FlightForm()
        {
            Text = "Flight Booking System";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(620, 610);
            Ui.AddTitle(this, "Flight Booking System");
            int y = 75;
            Ui.AddLabel(this, "Passenger Age:", 35, y); txtAge = Ui.AddTextBox(this, 210, y); y += 45;
            Ui.AddLabel(this, "Number of Tickets:", 35, y); txtTickets = Ui.AddTextBox(this, 210, y); y += 45;
            Ui.AddLabel(this, "Baggage (kg per passenger):", 35, y); txtBaggage = Ui.AddTextBox(this, 210, y); y += 45;
            Ui.AddLabel(this, "Ticket Price ($):", 35, y); txtTicketPrice = Ui.AddTextBox(this, 210, y); txtTicketPrice.Text = "200"; y += 45;
            Ui.AddLabel(this, "Class:", 35, y); cboClass = Ui.AddCombo(this, 210, y, "Economy", "Business", "First Class"); y += 45;
            chkInsurance.Text = "Travel insurance (+$25 per ticket)";
            chkInsurance.AutoSize = true; chkInsurance.Location = new Point(210, y); Controls.Add(chkInsurance); y += 45;
            Ui.AddButton(this, "Calculate", 35, y, Calculate);
            Ui.AddButton(this, "Clear", 165, y, ClearForm);
            Ui.AddButton(this, "Exit", 295, y, Close);
            lblResult = Ui.AddResult(this, y + 55);
        }

        void Calculate()
        {
            if (!int.TryParse(txtAge.Text, out int age) || age < 1 || age > 100) { Ui.Error("Age must be between 1 and 100."); return; }
            if (!int.TryParse(txtTickets.Text, out int tickets) || tickets < 1 || tickets > 5) { Ui.Error("Tickets must be between 1 and 5."); return; }
            if (!decimal.TryParse(txtBaggage.Text, out decimal baggage) || baggage < 0 || baggage > 50) { Ui.Error("Baggage must be between 0 and 50 kg per passenger."); return; }
            if (!decimal.TryParse(txtTicketPrice.Text, out decimal price) || price <= 0) { Ui.Error("Enter a valid ticket price."); return; }
            if (age < 12 && cboClass.Text == "First Class") { Ui.Error("Passengers under 12 cannot book First Class."); return; }

            decimal basic = price * tickets;
            decimal ticketDiscountRate = tickets == 5 ? 0.10m : tickets >= 3 ? 0.05m : 0m;
            decimal ticketDiscount = basic * ticketDiscountRate;
            decimal ageDiscount = age < 12 ? basic * 0.20m : age >= 60 ? basic * 0.10m : 0m;
            decimal insurance = chkInsurance.Checked ? 25m * tickets : 0m;
            decimal total = basic - ticketDiscount - ageDiscount + insurance;

            lblResult.Text = $"Booking approved\nAge: {age} | Class: {cboClass.Text} | Tickets: {tickets}\nBaggage per passenger: {baggage:0.##} kg\nBasic ticket cost: {basic:C2}\nTicket discount: {ticketDiscount:C2}\nAge discount: {ageDiscount:C2}\nInsurance: {insurance:C2}\nTOTAL: {total:C2}\nNote: No extra baggage fee was specified in the assignment.";
        }

        void ClearForm()
        {
            txtAge.Clear(); txtTickets.Clear(); txtBaggage.Clear(); txtTicketPrice.Text = "200";
            cboClass.SelectedIndex = 0; chkInsurance.Checked = false; lblResult.Text = "";
        }
    }
}
