using Microsoft.VisualBasic.Devices;
using pacho_ang_data.StudentApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace pacho_ang_data
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //declare input
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string course = cbCourse.SelectedItem.ToString();
            string section = cbSection.SelectedItem.ToString();
            int age;
            //validate input
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section)) 
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            //validate input age
            if (int.TryParse(txtAge.Text.Trim(), out age)) 
            {
                MessageBox.Show("Please enter a valid age. ");
            }
            //call connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                //create query to insert records to the database
                string query = "INSERT INTO students (Firstname, Lastname, Course, Section, Age)" +
                    "VALUES (@Firstname, @Lastname, @Course, @Section, @Age)";
                
                //create sql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters 
                cmd.Parameters.AddWithValue("@Firstname", firstname);
                cmd.Parameters.AddWithValue("Lastname", lastname);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Section", section);
                cmd.Parameters.AddWithValue("@Age", age);
                //execute 
                cmd.ExecuteNonQuery();
                MessageBox.Show("student register successfully");
                
                txtFirstName.Clear();
                txtLastName.Clear();
                cbCourse.SelectedIndex = -1;
                cbSection.SelectedIndex = -1;

            }
            catch (Exception ex) 
            {
                //show error
                MessageBox.Show(ex.Message);
            }
            finally 
            { 
                db.Close(); 
            }
        }
    }
}
