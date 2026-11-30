using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BillingSystem.Database;
using BillingSystem.Utils;

namespace BillingSystem
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            this.BackColor = AppTheme.BackgroundColor;
            btnSave.BackColor = AppTheme.SuccessColor;
            btnSave.ForeColor = Color.White;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string retypePassword = txtRetypePassword.Text;

            // 1. Empty field guard
            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(retypePassword))
            {
                MessageBox.Show("Please fill in all password fields.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Verify Current Password against database using AppSession.CurrentUserID
            if (!VerifyCurrentPassword(AppSession.CurrentUserID, currentPassword))
            {
                MessageBox.Show("Current Password is incorrect.",
                    "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCurrentPassword.Focus();
                txtCurrentPassword.SelectAll();
                return;
            }

            // 3. Verify New Password and Retype Password match
            if (newPassword != retypePassword)
            {
                MessageBox.Show("New Password and Retype Password do not match.",
                    "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRetypePassword.Focus();
                txtRetypePassword.SelectAll();
                return;
            }

            // 4. Validate all 5 Password Complexity rules (reports all unmet rules at once)
            List<string> missingRules = GetMissingPasswordRules(newPassword);
            if (missingRules.Count > 0)
            {
                string message = "New Password does not meet the following requirement(s):\n\n• " +
                                 string.Join("\n• ", missingRules);
                MessageBox.Show(message,
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                txtNewPassword.SelectAll();
                return;
            }

            // 5. Update password in Users table using parameterized query on UserID
            if (UpdateUserPassword(AppSession.CurrentUserID, newPassword))
            {
                AuditLogger.Log("CHANGE_PASSWORD",
                    $"{AppSession.CurrentUsername} ({AppSession.CurrentRole}) changed their password.");

                MessageBox.Show("Password changed successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private bool VerifyCurrentPassword(int userId, string enteredPassword)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT Password FROM Users WHERE UserID = @UserID;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            string dbPassword = result.ToString();
                            return dbPassword == enteredPassword;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error verifying password:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private List<string> GetMissingPasswordRules(string password)
        {
            var missing = new List<string>();

            if (password.Length < 8)
                missing.Add("Must be at least 8 characters long.");

            if (!password.Any(char.IsUpper))
                missing.Add("Must contain at least one (1) uppercase letter (A-Z).");

            if (!password.Any(char.IsLower))
                missing.Add("Must contain at least one (1) lowercase letter (a-z).");

            if (!password.Any(char.IsDigit))
                missing.Add("Must contain at least one (1) numeric digit (0-9).");

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                missing.Add("Must contain at least one (1) special character (e.g. !@#$%^&*).");

            return missing;
        }

        private bool UpdateUserPassword(int userId, string newPassword)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewPassword", newPassword);
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error updating password:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}