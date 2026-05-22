using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
namespace Gym_Management_System
{
    public partial class TrainerControl : UserControl
    {
        private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Gym-Management-System;Integrated Security=True";

        public TrainerControl()
        {
            InitializeComponent();
            ShowAllRecords();
        }

        private void ShowAllRecords()
        {
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                string query = "SELECT Id, Name, Age FROM Trainers";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt); // ← this auto opens and closes connection, no conn.Open() needed!
                dgTrainers.ItemsSource = dt.DefaultView;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                conn.Open();
                string name = txtName.Text;
                int age = int.Parse(txtAge.Text);
                string query = "INSERT INTO Trainers (Name, Age) VALUES ('" + name + "', '" + age + "')";
                SqlCommand cmd = new SqlCommand(query, conn);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Trainer added successfully!");
                    ClearTrainerInputs();
                    ShowAllRecords();
                }
                else
                {
                    MessageBox.Show("Trainer could not be added.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                conn.Open();
                int id = int.Parse(txtTrainerId.Text);
                string name = txtName.Text;
                    int age = int.Parse(txtAge.Text);
                
                string query = "UPDATE Trainers SET Name='" + name + "', Age='" + age + "' WHERE Id='" + id + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Trainer updated successfully!");
                    ClearTrainerInputs();
                    ShowAllRecords();
                }
                else
                {
                    MessageBox.Show("No Trainer found with that ID.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            try
            {
                conn.Open();
                int id = int.Parse(txtTrainerId.Text);
                string query = "DELETE FROM Trainers WHERE Id='" + id + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Trainer deleted successfully!");
                    ClearTrainerInputs();
                    ShowAllRecords();
                }
                else
                {
                    MessageBox.Show("No Trainer found with that ID.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ClearTrainerInputs()
        {
            txtTrainerId.Clear();
            txtName.Clear();
            txtAge.Clear();
        }
    }
}