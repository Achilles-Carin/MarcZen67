using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarcZen
{
    public partial class Payments : Form
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS;Database=rental_system;Trusted_Connection=True;";

        public Payments()
        {
            InitializeComponent();

            // Ensure DataGridView auto-generates columns
            dgv.AutoGenerateColumns = true;

            // Wire the inner TextBox TextChanged event
            tbSearch.InnerTextBox.TextChanged += tbSearch_TextChanged;

            if (timerDate != null)
            {
                timerDate.Tick -= Timer_Tick;
                timerDate.Tick += Timer_Tick;
                timerDate.Interval = 1000;
                timerDate.Start();
            }

            UpdateDateTimeLabel();
        }


        private void Payments_Load(object sender, EventArgs e)
        {
            LoadPayments();
            LoadFilter();
        }



        //public TextBox InnerTextBox => textBox; // add this property
        private void LoadPayments()
        {
            string query = @"
                SELECT 
                    p.PaymentID,
                    c.FullName AS Customer,
                    p.Amount,
                    p.Status,
                    p.DateCreated
                FROM Payments p
                INNER JOIN Customers c ON p.CustomerID = c.CustomerID
                ORDER BY p.DateCreated DESC;
            ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgv.DataSource = dt;

                    // Format columns AFTER assigning DataSource
                    if (dgv.Columns["PaymentID"] != null)
                        dgv.Columns["PaymentID"].Width = 60;

                    if (dgv.Columns["Customer"] != null)
                        dgv.Columns["Customer"].Width = 150;

                    if (dgv.Columns["Amount"] != null)
                        dgv.Columns["Amount"].DefaultCellStyle.Format = "C2";

                    if (dgv.Columns["DateCreated"] != null)
                        dgv.Columns["DateCreated"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

                    if (dgv.Columns["Status"] != null)
                        dgv.Columns["Status"].Width = 100;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments: " + ex.Message);
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgv.DataSource != null)
            {
                string search = tbSearch.InnerTextBox.Text.Replace("'", "''"); // escape quotes
                (dgv.DataSource as DataTable).DefaultView.RowFilter =
                    $"Customer LIKE '%{search}%'";
            }
        }


        private void LoadFilter()
        {
            cbFilter.Items.Clear();
            cbFilter.Items.Add("All");
            cbFilter.Items.Add("Completed");
            cbFilter.Items.Add("Pending");

            cbFilter.InnerComboBox.SelectedIndexChanged -= cbFilter_SelectedIndexChanged;
            cbFilter.InnerComboBox.SelectedIndexChanged += cbFilter_SelectedIndexChanged;

            cbFilter.InnerComboBox.SelectedIndex = 0; // trigger filter
        }
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filter = cbFilter.InnerComboBox.SelectedItem.ToString();
            if (filter == "All")
            {
                (dgv.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                (dgv.DataSource as DataTable).DefaultView.RowFilter =
                    $"Status = '{filter}'";
            }
        }



        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row.");
                return;
            }

            string id = dgv.SelectedRows[0].Cells["PaymentID"].Value.ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DELETE FROM Payments WHERE PaymentID = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadPayments();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = "PaymentsReport.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // headers
                    for (int i = 0; i < dgv.Columns.Count; i++)
                        sw.Write(dgv.Columns[i].HeaderText + ",");
                    sw.WriteLine();

                    // rows
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgv.Columns.Count; i++)
                                sw.Write(row.Cells[i].Value + ",");
                            sw.WriteLine();
                        }
                    }
                }
                MessageBox.Show("Exported Successfully!");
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var form8 = new Login();
            form8.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form8.Show();
        }



        private void Payments_Load_1(object sender, EventArgs e)
        {
            LoadPayments();
            LoadFilter();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form9 = new NewCustomer();
            

        }
    }
}
