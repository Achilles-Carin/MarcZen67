using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MarcZen
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();

            // Use the designer timer if present
            if (timerDate != null)
            {
                // prevent double-wiring
                timerDate.Tick -= Timer_Tick;
                timerDate.Tick += Timer_Tick;
                timerDate.Interval = 1000;
                timerDate.Start();
            }

            UpdateDateTimeLabel();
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

        private void btnPayments_Click(object sender, EventArgs e)
        {
            var form7 = new Payments();
            form7.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form7.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // previously used `Login` which likely does not exist — use LoginSigninLogout
            var form8 = new Login();
            form8.FormClosed += (s, args) => this.Close(); // close main when form2 closes
            this.Hide(); // keep application message loop running
            form8.Show();
        }

        private string connectionString =
    "Server=localhost\\SQLEXPRESS;Database=finalDB;Trusted_Connection=True;";
        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadStats();
            LoadIncomeChart();
            LoadActiveRentalsChart();
        }
        private void LoadStats()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Total Vehicles
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Vehicles;", con))
                    lblVehicles.Text = cmd.ExecuteScalar().ToString();

                // Total Customers
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Customers;", con))
                    lblCustomers.Text = cmd.ExecuteScalar().ToString();

                // Total Revenue
                using (SqlCommand cmd = new SqlCommand("SELECT SUM(TotalAmount) FROM Rentals;", con))
                {
                    object val = cmd.ExecuteScalar();
                    lblRevenue.Text = val == DBNull.Value ? "0" : val.ToString();
                }

                // Maintenance
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Vehicles WHERE Status='Maintenance';", con))
                    lblMaintenance.Text = cmd.ExecuteScalar().ToString();
            }
        }
        private void LoadIncomeChart()
        {
            chart1.Series[0].Points.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            SELECT FORMAT(StartDate, 'MM') AS Month, SUM(TotalAmount)
            FROM Rentals
            GROUP BY FORMAT(StartDate, 'MM')
        ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string month = dr["Month"].ToString();
                        double amount = Convert.ToDouble(dr[1]);

                        chart1.Series[0].Points.AddXY(month, amount);
                    }
                }
            }
        }
        private void LoadActiveRentalsChart()
        {
            List<double> data = new List<double>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            SELECT FORMAT(StartDate, 'MM') AS Month, COUNT(*)
            FROM Rentals
            WHERE Status='Active'
            GROUP BY FORMAT(StartDate, 'MM')
        ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        data.Add(Convert.ToDouble(dr[1]));
                }
            }

            cartesianChart1.Series = new SeriesCollection
    {
        new LineSeries
        {
            Title = "Active Rentals",
            Values = new ChartValues<double>(data)
        }
    };

            cartesianChart1.AxisX.Clear();
            cartesianChart1.AxisX.Add(new Axis { Title = "Month" });

            cartesianChart1.AxisY.Clear();
            cartesianChart1.AxisY.Add(new Axis { Title = "Active Rentals" });
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
