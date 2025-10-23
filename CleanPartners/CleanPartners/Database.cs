using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CleanPartners
{
    public class Database
    {
        private string connectionString = @"Data Source=DESKTOP-VQ2LVVF;Initial Catalog=CleanPlanetPartners2;Integrated Security=True";

        public DataTable GetPartners()
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Партнеры ORDER BY [Наименование партнера]";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        public DataTable GetPartnerServices(int partnerId)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT ус.[Наименование услуги], ис.[Количество услуг], ис.[Дата выполнения]
                                   FROM История_услуг_партнеров ис
                                   INNER JOIN Услуги ус ON ис.ID_услуги = ус.ID_услуги
                                   WHERE ис.ID_партнера = @PartnerId
                                   ORDER BY ис.[Дата выполнения] DESC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartnerId", partnerId);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории услуг: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        public DataTable GetPartnerById(int partnerId)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Партнеры WHERE ID_партнера = @PartnerId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartnerId", partnerId);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных партнера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        public bool AddPartner(string type, string name, string director, string phone, string email, string address, string inn, int rating)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Партнеры ([Тип партнера], [Наименование партнера], Руководитель, [Телефон партнера], 
                                   [Электронная почта партнера], [Юридический адрес партнера], ИНН, Рейтинг)
                                   VALUES (@Type, @Name, @Director, @Phone, @Email, @Address, @Inn, @Rating)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Type", type);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Director", director);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@Email", email ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Address", address ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Inn", inn ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Rating", rating);
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении партнера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdatePartner(int partnerId, string type, string name, string director, string phone, string email, string address, string inn, int rating)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE Партнеры SET [Тип партнера] = @Type, [Наименование партнера] = @Name,
                                   Руководитель = @Director, [Телефон партнера] = @Phone, [Электронная почта партнера] = @Email,
                                   [Юридический адрес партнера] = @Address, ИНН = @Inn, Рейтинг = @Rating
                                   WHERE ID_партнера = @PartnerId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartnerId", partnerId);
                        command.Parameters.AddWithValue("@Type", type);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Director", director);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@Email", email ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Address", address ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Inn", inn ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Rating", rating);
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении партнера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetServices()
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Услуги ORDER BY [Наименование услуги]";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке услуг: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }
    }
}