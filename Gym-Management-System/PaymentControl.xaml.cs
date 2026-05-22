using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Gym_Management_System
{
    public partial class PaymentControl : UserControl
    {
        public PaymentControl()
        {
            InitializeComponent();
            LoadPaymentStatusGrid();
        }

        private void LoadPaymentStatusGrid()
        {
            using (var conn = new Microsoft.Data.SqlClient.SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Gym-Management-System;Integrated Security=True"))
            {
                try
                {
                    // Now you just fetch the table exactly as it is!
                    string query = "SELECT Username, SubscriptionPlan, ExpiryDate, Status, ExpiresIn FROM PaymentHistory ORDER BY PaymentDate DESC";

                    var cmd = new SqlCommand(query, conn);
                    var adapter = new SqlDataAdapter(cmd);
                    var dt = new DataTable();

                    adapter.Fill(dt);
                    dgPaymentHistory.ItemsSource = dt.DefaultView;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }
        private void ReceivePaymentButton_Click(object sender, RoutedEventArgs e)
        {
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Gym-Management-System;Integrated Security=True");
            try
            {
                conn.Open();

                string username = txtUsername.Text;
                string plan = cmbSubscription.Text;
                DateTime paymentDate = DateTime.Now.Date;
                DateTime expiryDate = paymentDate;

                if (plan == "1 Month")
                {
                    expiryDate = paymentDate.AddMonths(1);
                }
                else if (plan == "3 Months")
                {
                    expiryDate = paymentDate.AddMonths(3);
                }
                else if (plan == "6 Months")
                {
                    expiryDate = paymentDate.AddMonths(6);
                }

                // Calculate Status and ExpiresIn for the new columns
                string status = "Active";
                if (expiryDate < paymentDate)
                {
                    status = "Expired";
                }

                int expiresIn = (expiryDate - paymentDate).Days;

                // Updated query with concatenation to include Status and ExpiresIn
                string query = "INSERT INTO PaymentHistory (Username, SubscriptionPlan, PaymentDate, ExpiryDate, Status, ExpiresIn) VALUES ('" + username + "', '" + plan + "', '" + paymentDate.ToString("yyyy-MM-dd") + "', '" + expiryDate.ToString("yyyy-MM-dd") + "', '" + status + "', " + expiresIn + ")";

                SqlCommand cmd = new SqlCommand(query, conn);
                int result = cmd.ExecuteNonQuery();

                conn.Close();

                if (result > 0)
                {
                    MessageBox.Show("Payment recorded successfully!");
                    txtUsername.Clear();

                    LoadPaymentStatusGrid();
                }
                else
                {
                    MessageBox.Show("Payment could not be recorded..");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}