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
        public partial class NewCustomer : Form
        {
            private string connectionString = "Server=localhost\\SQLEXPRESS;Database=finalDB;Trusted_Connection=True;";

            public NewCustomer()
            {
                InitializeComponent();
            }

            private void tbName_Paint(object sender, PaintEventArgs e)
            {

            }

            private void cbVehicle_Paint(object sender, PaintEventArgs e)
            {

            }

            private void dtpStartDate_ValueChanged(object sender, EventArgs e)
            {

            }

            private void btnExit_Click(object sender, EventArgs e)
            {
                Close();
            }

            private void tbEmail_Paint(object sender, PaintEventArgs e)
            {

            }

            private void tbName_Paint_1(object sender, PaintEventArgs e)
            {

            }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            // Validate input using RoundedTextBoxContainer's TextValue
            if (string.IsNullOrWhiteSpace(tbName.TextValue))
            {
                MessageBox.Show("Please enter customer name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbName.InnerTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbEmail.TextValue))
            {
                MessageBox.Show("Please enter customer email.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbEmail.InnerTextBox.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "INSERT INTO Customers (FullName, Email, StartDate) VALUES (@FullName, @Email, @StartDate)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", tbName.TextValue.Trim());
                        cmd.Parameters.AddWithValue("@Email", tbEmail.TextValue.Trim());
                        cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // After adding a customer, refresh the customer data in the Customers form
                            Customers.Instance.LoadCustomers();

                            // Clear inputs after adding
                            tbName.TextValue = "";
                            tbEmail.TextValue = "";
                            dtpStartDate.Value = DateTime.Now;
                        }
                        else
                        {
                            MessageBox.Show("Failed to add customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
