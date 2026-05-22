using System;
using System.Data;
using Microsoft.Data.SqlClient; // Remember: You still MUST install the NuGet package for this to work!
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gym_Management_System
{
    public partial class MemberControl : UserControl
    {
        private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Gym-Management-System;Integrated Security=True";

        // 1. Declare the connection at the class level so it can be used anywhere in this screen

        public MemberControl()
        {
            InitializeComponent();
            ShowAllRecords();
        }
        public void ShowAllRecords()
        {
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Id, Name, Age, Phone FROM Members", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgMembers.ItemsSource = dt.DefaultView;



            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text;
            int age = int.Parse(txtAge.Text);
            string phone = txtPhone.Text;
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                conn.Open();
                SqlCommand command = new SqlCommand("insert into Members(name,age,phone)  values ('" + name + "','" + age + "','" + phone + "')", conn);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Record Added Successfully!");
                }
                else
                {
                    MessageBox.Show("Record could not be added.");
                }
                conn.Close();
                ShowAllRecords();


            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(txtMemberId.Text);
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            string name = txtName.Text;
            int age = int.Parse(txtAge.Text);
            string phone = txtPhone.Text;
            try
            {
                conn.Open();
                SqlCommand command = new SqlCommand("update Members set(name= '" + name + "' , age ='" + age + "',phone= '" + phone + "' where @id='" + id + "')", conn);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Record Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Record could not be updated.");
                }
                conn.Close();
                ShowAllRecords();


            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

            int id = int.Parse(txtMemberId.Text);
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                conn.Open();
                SqlCommand command = new SqlCommand("delete from Members where id='" + id + "'", conn);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Record Deleted Successfully!");
                }
                else
                {
                    MessageBox.Show("Record could not be deleted.");
                }
                conn.Close();
                ShowAllRecords();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);

            }
        }
    }
}
