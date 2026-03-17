using pacho_ang_data.StudentApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pacho_ang_data
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //get username and password from database, remove extra space
            string username = txtUserName.Text.Trim();
            string password = txtPass.Text.Trim();
            if (username == "" || password =="") 
            {
                MessageBox.Show("Please Enter UserName  And Password");
                return;
            }
            //call db connect 
            DBConnect db = new DBConnect();
            try
            {
                db.Open();//open database
                // SQL. Query to connect
                string query = "SELECT COUNT(*) FROM user WHERE " +
                    "username=@username and password=@password";
                
                //create sql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters 
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //Execute query and get 
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1) 
                {
                    //i record found
                    MessageBox.Show("Login SuccessFull");
                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Hide();
                }
                else
                {
                    //no match founf
                    MessageBox.Show("invalid error");
                    return;
                }


            }
            catch (Exception ex)
            {
                //show error
                MessageBox.Show(ex.Message);
            }
            finally 
            {
                //close data base
                db.Close();
            }
        }
    }
}
