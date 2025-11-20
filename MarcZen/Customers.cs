using Simple_Statistics_App;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarcZen
{
    public partial class Customers : Form
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS;Database=finalDB;Trusted_Connection=True;";
        public static Customers Instance;

        public Customers()
        {
            InitializeComponent();
            Instance = this;

            // Ensure DataGridView generates columns automatically
            dgv.AutoGenerateColumns = true;

            // Wire up the Load event if not done in designer
            this.Load += Customers_Load;
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        public void LoadCustomers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Get CustomerID, FullName, Email, StartDate
                    string query = @"
                        SELECT CustomerID, FullName, Email, StartDate
                        FROM Customers
                        ORDER BY CustomerID DESC
                    ";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgv.DataSource = dt;

                    // Format columns after assigning DataSource
                    if (dgv.Columns["CustomerID"] != null)
                        dgv.Columns["CustomerID"].Width = 60;

                    if (dgv.Columns["FullName"] != null)
                        dgv.Columns["FullName"].HeaderText = "Customer";

                    if (dgv.Columns["FullName"] != null)
                        dgv.Columns["FullName"].Width = 150;

                    if (dgv.Columns["Email"] != null)
                        dgv.Columns["Email"].Width = 200;

                    if (dgv.Columns["StartDate"] != null)
                    {
                        dgv.Columns["StartDate"].HeaderText = "Start Date";
                        dgv.Columns["StartDate"].Width = 120;
                        dgv.Columns["StartDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }


        private void UpdateDateTimeLabel()
        {
            if (lblDate == null) return;
            DateTime now = DateTime.Now; // local system time
            lblDate.Text = now.ToString("dddd, MMMM dd yyyy  |  hh:mm tt");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDateTimeLabel();
        }

        private void timerDate_Tick(object sender, EventArgs e)
        {
            UpdateDateTimeLabel();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var form1 = new Dashboard();
            form1.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form1.Show();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            var form2 = new Inventory();
            form2.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form2.Show();
        }

        private void btnRentalTransaction_Click(object sender, EventArgs e)
        {
            var form3 = new RentalTransaction();
            form3.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form3.Show();
        }
        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            var form4 = new Maintenance();
            form4.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form4.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var form6 = new Reports();
            form6.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form6.Show();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            var form7 = new Payments();
            form7.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form7.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var form8 = new Login();
            form8.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form8.Show();
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to remove.", "Remove Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete the selected customer(s)?",
                                                  "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    foreach (DataGridViewRow row in dgv.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            int customerId = Convert.ToInt32(row.Cells["CustomerID"].Value);

                            // Check if the customer has any rentals
                            string checkRentalsQuery = "SELECT COUNT(*) FROM Rentals WHERE CustomerID = @CustomerID";
                            using (SqlCommand checkCmd = new SqlCommand(checkRentalsQuery, con))
                            {
                                checkCmd.Parameters.AddWithValue("@CustomerID", customerId);

                                int rentalCount = (int)checkCmd.ExecuteScalar();
                                if (rentalCount > 0)
                                {
                                    MessageBox.Show("This customer has associated rentals and cannot be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return; // Stop deletion if there are rentals
                                }
                            }

                            // Proceed to delete customer
                            string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                // Refresh the DataGridView after deletion
                LoadCustomers();

                MessageBox.Show("Selected customer(s) deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV File|*.csv",
                Title = "Export Data",
                FileName = "Customers.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportDataGridViewToCSV(dgv, saveFileDialog.FileName);
                MessageBox.Show("Data exported successfully!", "Export Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ExportDataGridViewToCSV(DataGridView dgv, string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // Column headers
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sb.Append(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1)
                    sb.Append(",");
            }
            sb.AppendLine();

            // Rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sb.Append(row.Cells[i].Value?.ToString().Replace(",", ";"));
                        if (i < dgv.Columns.Count - 1)
                            sb.Append(",");
                    }
                    sb.AppendLine();
                }
            }

            System.IO.File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            NewCustomer newCustomerForm = new NewCustomer();
            newCustomerForm.ShowDialog();
        }
    }
}
