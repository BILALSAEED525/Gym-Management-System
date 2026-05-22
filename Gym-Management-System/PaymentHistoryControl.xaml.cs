using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Gym_Management_System
{
    public partial class PaymentHistoryControl : UserControl
    {
        // 1. Connection string at the class level for easy access
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Gym-Management-System;Integrated Security=True";

        public PaymentHistoryControl()
        {
            InitializeComponent();
            LoadAllHistory(); // Load everything the second the screen opens
        }

        // Method to load the entire ledger
        private void LoadAllHistory()
        {
            Microsoft.Data.SqlClient.SqlConnection conn = new(connectionString);
            try
            {
                // Simple SELECT to grab everything, sorted newest to oldest
                string query = "SELECT PaymentDate, Username, SubscriptionPlan FROM PaymentHistory ORDER BY PaymentDate DESC";

                SqlCommand cmd = new(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                adapter.Fill(dt);
                dgPaymentHistory.ItemsSource = dt.DefaultView;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading history: " + ex.Message);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Data.SqlClient.SqlConnection conn = new(connectionString);
            try
            {
                string searchName = txtSearchHistory.Text;

                
                string query = "SELECT PaymentDate, Username, SubscriptionPlan FROM PaymentHistory WHERE Username LIKE '%" + searchName + "%' ORDER BY PaymentDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                // Update the grid with the filtered results!
                dgPaymentHistory.ItemsSource = dt.DefaultView;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error searching: " + ex.Message);
            }
        }
    }
}