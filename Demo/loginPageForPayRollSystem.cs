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
using Demmform;

namespace Demo
{
    public partial class loginPageForPayRollSystem : Form
    {
        private  readonly string sqlCon =  (@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");

        public loginPageForPayRollSystem()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = loginIdTextBox.Text.Trim();
            string password = loginIdPasswordBox.Text.Trim();

            // Hash the password (you should use a secure hash function like bcrypt)
            string adminPAssword = AdminPAssword(password);

            // Query to check if the user exists in the database
            string query = "SELECT COUNT(*) FROM System_Admin WHERE Sys_User_name = @Username AND Sys_User_password = @PasswordHash";

            //if(loginIdTextBox.Text == "" || loginIdPasswordBox.Text == "")
            //{
            //    homePageForPayRollSystem HomePage = new homePageForPayRollSystem();
            //    HomePage.Show();
            //}
            //else if(loginIdTextBox.Text =="Admin" & loginIdPasswordBox.Text =="Admin")
            //{
            //    homePageForPayRollSystem HomePage = new homePageForPayRollSystem();
            //    HomePage.Show();
            //}
            //else
            //{
            //    MessageBox.Show("User Login Error");
            //}

            using (SqlConnection connection = new SqlConnection(sqlCon))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", adminPAssword);

                    int count = (int)command.ExecuteScalar();

                    if (count == 1)
                    {
                        MessageBox.Show("Login successful!");
                        // Redirect to the main application or perform other actions here
                        homePageForPayRollSystem home = new homePageForPayRollSystem();
                        loginPageForPayRollSystem login  = new loginPageForPayRollSystem();

                        home.Show();
                      

                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
            }
        }

        private string AdminPAssword(string password)
        {
            return password;
        }

        private void loginPageForPayRollSystem_Load(object sender, EventArgs e)
        {

        }
    }

        
    }