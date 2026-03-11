using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CLEARANCE_WITH_DB
{
    // 1. Ensure ": Form" is here so the Designer works!
    public partial class Form1 : Form
    {
        // 2. Put the connection string here so ALL buttons can use it.
        // Make sure the path to your .accdb file is correct!
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Admin\Documents\CLEARANCEDB.accdb;";

        public Form1()
        {
            InitializeComponent();
        }

        // INSERT BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO [USER] ([UNAME],[PWORD]) VALUES (?, ?)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        // Use .Trim() to remove accidental spaces
                        cmd.Parameters.AddWithValue("?", USERNAMETXT.Text.Trim());
                        cmd.Parameters.AddWithValue("?", PASSWORDTXT.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Clear textboxes after saving
                        USERNAMETXT.Clear();
                        PASSWORDTXT.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Insert Error: " + ex.Message);
                }
            }
        }

        // DELETE BUTTON
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(USERNAMETXT.Text))
            {
                MessageBox.Show("Please enter a Username to delete.");
                return;
            }

            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "DELETE FROM [USER] WHERE UNAME = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", USERNAMETXT.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("User deleted successfully!");
                            USERNAMETXT.Clear();
                            PASSWORDTXT.Clear();
                        }
                        else
                        {
                            MessageBox.Show("User not found in database.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete Error: " + ex.Message);
                }
            }
        }
    } // End of Class
} // End of Namespace