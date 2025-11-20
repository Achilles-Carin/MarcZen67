using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;

namespace MarcZen
{
    public partial class NewRental : Form
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS;Database=finalDB;Trusted_Connection=True;";
        private RentalTransaction parentForm;


        // Hardcoded vehicle prices (you can modify this to fetch from the DB if needed)
        private Dictionary<string, decimal> vehiclePrices = new Dictionary<string, decimal>
        {
            { "Honda Civic", 100.00m }, // Price per day for Model A
            { "Toyota Vios", 150.00m },
            { "Nissan Terra", 150.00m }
        };

        public NewRental(RentalTransaction parent)
        {
            InitializeComponent();
            btnAddRental.Style = RoundedButton.ButtonStyles.ButtonZ;
            btnExit.Style = RoundedButton.ButtonStyles.ButtonY;

            parentForm = parent;

            LoadVehicles();
        }
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT CustomerID, FullName FROM Customers"; // Fetching customer ID and name

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Create a DataTable to hold the customers
                    DataTable customers = new DataTable();
                    customers.Load(reader);

                    // Bind the ComboBox to the customer data
                    cbName.DataSource = customers;
                    cbName.DisplayMember = "FullName";  // Display the customer name in the ComboBox
                    cbName.ValueMember = "CustomerID";  // Use CustomerID as the value
                }
            }
        }


        private void LoadVehicles()
        {
            cbVehicle.InnerComboBox.Items.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT VehicleID, Model FROM Vehicles";  // Ensure to select VehicleID too

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Create a DataTable to hold the vehicles and then bind it to the ComboBox
                    DataTable vehicles = new DataTable();
                    vehicles.Load(reader);

                    // Bind the DataTable to the ComboBox
                    cbVehicle.InnerComboBox.DataSource = vehicles;
                    cbVehicle.InnerComboBox.DisplayMember = "Model";  // Display the vehicle model in the ComboBox
                    cbVehicle.InnerComboBox.ValueMember = "VehicleID";  // Use the VehicleID as the value
                }
            }
        }

        private void btnAddRental_Click(object sender, EventArgs e)
        {
            // Validate input
            if (cbName.SelectedValue == null) // Validate if customer is selected
            {
                MessageBox.Show("Please select a customer.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if a vehicle is selected
            if (cbVehicle.InnerComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a vehicle.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the vehicle model from the selected item
            string vehicleModel = cbVehicle.InnerComboBox.SelectedItem.ToString();  // Now it's getting the correct Model string

            // Calculate rental amount
            decimal totalAmount = CalculateTotalAmount(vehicleModel, dtpStartDate.Value, dtpEndDate.Value);
            if (totalAmount <= 0)
            {
                return; // Don't proceed if calculation failed
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                    INSERT INTO Rentals (CustomerID, VehicleID, StartDate, EndDate, Amount)
                    VALUES (@CustomerID, @VehicleID, @StartDate, @EndDate, @Amount)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Use the selected CustomerID
                        cmd.Parameters.AddWithValue("@CustomerID", cbName.SelectedValue);  // Now using ComboBox value
                        cmd.Parameters.AddWithValue("@VehicleID", cbVehicle.InnerComboBox.SelectedValue); // Using selected VehicleID

                        cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value);
                        cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value);
                        cmd.Parameters.AddWithValue("@Amount", totalAmount); // Adding calculated amount

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Rental transaction added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh the Rental Transaction DataGridView
                            RentalTransaction.Instance.LoadRentals();

                            // Optionally, refresh the Customers DataGridView
                            Customers.Instance.LoadCustomers();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add rental transaction.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding rental transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private decimal CalculateTotalAmount(string vehicleModel, DateTime startDate, DateTime endDate)
        {
            // Check if the vehicleModel is found in the dictionary
            if (!vehiclePrices.ContainsKey(vehicleModel))
            {
                MessageBox.Show($"Invalid vehicle model: {vehicleModel}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }

            decimal pricePerDay = vehiclePrices[vehicleModel];
            MessageBox.Show($"Price per day for {vehicleModel}: {pricePerDay}", "Vehicle Price", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Calculate rental days
            int rentalDays = (endDate - startDate).Days;
            MessageBox.Show($"Rental Days: {rentalDays}", "Rental Days", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (rentalDays <= 0)
            {
                MessageBox.Show("Rental days must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            decimal totalAmount = pricePerDay * rentalDays;
            MessageBox.Show($"Total Amount: {totalAmount}", "Total Calculation", MessageBoxButtons.OK, MessageBoxIcon.Information);

            return totalAmount;
        }


        private int GetCustomerID(string name)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT CustomerID FROM Customers WHERE FullName=@Name";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        private int GetVehicleID(string model)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT VehicleID FROM Vehicles WHERE Model=@Model";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Model", model);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
