using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BillingSystem.Database;
using BillingSystem.Utils;

namespace BillingSystem
{
    public partial class frmBillingHistory : Form
    {
        private readonly int _customerId;

        public frmBillingHistory(int customerId)
        {
            InitializeComponent();
            _customerId = customerId;
        }

        private void frmBillingHistory_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            LoadCustomerName();
            LoadBillingRecords();
        }

        private void ApplyTheme()
        {
            this.BackColor = AppTheme.BackgroundColor;
            lblCustomerTitle.ForeColor = AppTheme.PrimaryColor;
            dgvBillingHistory.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.PrimaryColor;
            dgvBillingHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBillingHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvBillingHistory.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.GridRowAlt;
        }

        private void LoadCustomerName()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT FullName FROM Customers WHERE CustomerID = @CustomerID;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", _customerId);
                        object result = cmd.ExecuteScalar();
                        string fullName = result != null ? result.ToString() : "Unknown Customer";
                        lblCustomerTitle.Text = $"Billing History – {fullName}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customer details:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBillingRecords()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // Ordered chronologically by BillingID ASC (oldest to newest) to show meter progression
                    string sql = @"SELECT 
                                       BillingMonth AS 'Billing Month',
                                       PreviousReading AS 'Previous Reading',
                                       PresentReading AS 'Present Reading',
                                       Consumption AS 'Consumption',
                                       RatePerCubic AS 'Rate Per Cubic',
                                       TotalAmount AS 'Total Amount',
                                       Status AS 'Status'
                                   FROM Billing
                                   WHERE CustomerID = @CustomerID
                                   ORDER BY BillingID ASC;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", _customerId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvBillingHistory.DataSource = dt;

                            // Popup 2: Inform user when the customer has zero billing records
                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("No billing records were found for this customer.",
                                    "No Billing Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading billing history:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}