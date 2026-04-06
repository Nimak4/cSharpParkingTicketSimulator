namespace Parking_Ticket_Simulator
{
    public partial class ParkingTicketSimForm : Form
    {
        public ParkingTicketSimForm()
        {
            InitializeComponent();
        }

        private void buttonCheckCar_Click(object sender, EventArgs e)
        {
            // Car info
            string makeInput = textBoxMake.Text;
            string modelInput = textBoxModel.Text;
            string colorInput = textBoxColor.Text;
            string licenseInput = textBoxLicense.Text;

            // Police officer info & parking info
            string nameInput = textBoxName.Text;
            if (int.TryParse(textBoxBadge.Text, out int badgeInput) &&
               (int.TryParse(textBoxMinsPurch.Text, out int minsPurchInput)) &&
               (int.TryParse(textBoxMinsParkd.Text, out int minsParkedInput)))
            {
                var userCar = new ParkedCar(makeInput, modelInput, colorInput, licenseInput, minsParkedInput);
                var userMeter = new ParkingMeter(minsPurchInput);
                var userOfficer = new PoliceOfficer(nameInput, badgeInput);

                ParkingTicket userTicket = userOfficer.ExamineCar(userCar, userMeter);


                if (userTicket != null)
                {
                    // update the other form!
                    var displayTicket = new DisplayForm();

                    displayTicket.labelMake.Text = makeInput;
                    displayTicket.labelModel.Text = modelInput;
                    displayTicket.labelColor.Text = colorInput;
                    displayTicket.labelLicense.Text = licenseInput;

                    displayTicket.labelName.Text = nameInput;
                    displayTicket.labelBadge.Text = badgeInput.ToString();

                    displayTicket.labelMinsPurch.Text = minsPurchInput.ToString();
                    displayTicket.labelMinsParkd.Text = minsParkedInput.ToString();
                    
                    
                    displayTicket.labelFine.Text = userTicket._fineAmount.ToString();

                    displayTicket.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Car is not in violation!");
                }
            }
            else
            {
                MessageBox.Show("Please be sure to only enter full numbers!");
            }



        }
    }
}
