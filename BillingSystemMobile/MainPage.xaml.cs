
using Microsoft.Maui.Controls;

namespace BillingSystemMobile
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Recomputes the Total Amount whenever
        // Previous Reading, Present Reading,
        // or Rate Per Cubic changes.
        private void OnReadingChanged(object sender, TextChangedEventArgs e)
        {
            ComputeTotal();
        }

        // Computes the total billing amount.
        private void ComputeTotal()
        {
            // Validate Previous Reading
            if (!int.TryParse(entryPreviousReading.Text, out int previous))
            {
                entryTotalAmount.Text = string.Empty;
                return;
            }

            // Validate Present Reading
            if (!int.TryParse(entryPresentReading.Text, out int present))
            {
                entryTotalAmount.Text = string.Empty;
                return;
            }

            // Validate Rate Per Cubic
            if (!decimal.TryParse(entryRate.Text, out decimal rate))
            {
                entryTotalAmount.Text = string.Empty;
                return;
            }

            // Calculate consumption
            int consumption = present - previous;

            // Prevent negative consumption
            if (consumption < 0)
            {
                entryTotalAmount.Text = "Invalid readings";
                return;
            }

            // Calculate total amount
            decimal total = consumption * rate;

            entryTotalAmount.Text = total.ToString("N2");
        }

        // Save button placeholder.
        // Database functionality will be added in Activity 9.
        private async void OnSaveBillClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync(
                "Info",
                "Save functionality will be connected to the database in Activity 9.",
                "OK");
        }
    }
}
