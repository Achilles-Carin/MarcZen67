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
using System.Xml.Linq;

namespace MarcZen
{
    public partial class NewCustomer : Form
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS;Database=rental_system;Trusted_Connection=True;";
        private Customers parentForm;

        public NewCustomer(Customers parent)
        {
            InitializeComponent();
            btnAddCustomer.Style = RoundedButton.ButtonStyles.ButtonZ;
            btnExit.Style = RoundedButton.ButtonStyles.ButtonY;

            parentForm = parent;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnAddCustomerl_Click(object sender, EventArgs e)
        {
            // VALIDATION
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Please enter customer name.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    // Use FullName like in NewRental.cs
                    string query = @"INSERT INTO Customers (FullName) VALUES (@name)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", tbName.Text.Trim());

                        cmd.ExecuteNonQuery();

                        parentForm.LoadCustomers();
                    }
                }

                MessageBox.Show("Customer added successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}