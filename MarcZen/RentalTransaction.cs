using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace MarcZen
{
    public partial class RentalTransaction : Form
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS;Database=finalDB;Trusted_Connection=True;";
        public static RentalTransaction Instance;
        public RentalTransaction()
        {
            InitializeComponent();
            btnNewRental.Style = RoundedButton.ButtonStyles.ButtonZ;
            Instance = this;
            // Ensure DataGridView generates columns automatically
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.ScrollBars = ScrollBars.Both;  // Allow scrolling for both horizontal and vertical bars
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Select whole row on click
            dgv.AutoGenerateColumns = true;
        }

        private void RentalTransaction_Load(object sender, EventArgs e)
        {
            LoadRentals();
        }

        public void LoadRentals()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                SELECT r.RentalID, c.FullName AS Customer, v.Model AS Vehicle, 
                       r.StartDate, r.EndDate, r.TotalAmount, r.Status
                FROM Rentals r
                INNER JOIN Customers c ON r.CustomerID = c.CustomerID
                INNER JOIN Vehicles v ON r.VehicleID = v.VehicleID
                ORDER BY r.StartDate DESC
            ";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Debugging: Verify row count
                    MessageBox.Show($"Data loaded. Rows count: {dt.Rows.Count}", "Data Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Bind data to DataGridView
                    dgv.DataSource = dt;
                    dgv.Refresh(); // Force a refresh to update the DataGridView

                    // Check if rows are loaded
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show($"Total rows in DataGridView: {dgv.Rows.Count}", "Row Count", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Format columns after assigning DataSource
                    if (dgv.Columns["RentalID"] != null)
                        dgv.Columns["RentalID"].Width = 60;

                    if (dgv.Columns["Customer"] != null)
                        dgv.Columns["Customer"].Width = 150;

                    if (dgv.Columns["Vehicle"] != null)
                        dgv.Columns["Vehicle"].Width = 120;

                    if (dgv.Columns["StartDate"] != null)
                        dgv.Columns["StartDate"].DefaultCellStyle.Format = "yyyy-MM-dd";

                    if (dgv.Columns["EndDate"] != null)
                        dgv.Columns["EndDate"].DefaultCellStyle.Format = "yyyy-MM-dd";

                    if (dgv.Columns["TotalAmount"] != null)
                        dgv.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rentals: " + ex.Message);
            }
        }


        private void MarcZen_Load(object sender, EventArgs e)
        {
            // Start the timer on load
            Timer timer = new Timer();
            timer.Interval = 1000; // 1 second
            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateDateTimeLabel();
        }

        private void UpdateDateTimeLabel()
        {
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

        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            var form4 = new Maintenance();
            form4.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form4.Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            var form5 = new Customers();
            form5.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form5.Show();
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

        private void btnNewRental_Click(object sender, EventArgs e)
        {
            // Pass current form to NewRental
            NewRental newRentalForm = new NewRental(this);
            newRentalForm.ShowDialog();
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
                FileName = "Rental_Transactions.csv"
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

            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sb.Append(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1)
                    sb.Append(",");
            }
            sb.AppendLine();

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




        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgv.DataSource != null)
            {
                (dgv.DataSource as DataTable).DefaultView.RowFilter =
                    $"Customer LIKE '%{tbSearch.Text}%' OR Vehicle LIKE '%{tbSearch.Text}%'";
            }
        }


        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
