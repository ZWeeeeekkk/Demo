using System;
using System.Data.SqlClient;

namespace CleanPartners
{
    public class CostCalculator
    {
        private string connectionString = @"Data Source=DESKTOP-VQ2LVVF;Initial Catalog=CleanPlanetPartners2;Integrated Security=True";

        public decimal CalculateServiceCost(int serviceId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Получаем базовую стоимость услуги
                    string query = @"SELECT [Минимальная стоимость для партнера] 
                                   FROM Услуги 
                                   WHERE ID_услуги = @ServiceId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        connection.Open();

                        var result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            decimal minPrice = Convert.ToDecimal(result);

                            // Расчет себестоимости (70% от минимальной цены + дополнительные затраты)
                            decimal materialCost = CalculateMaterialCost(serviceId);
                            decimal laborCost = CalculateLaborCost(serviceId);

                            return materialCost + laborCost;
                        }
                        return -1;
                    }
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private decimal CalculateMaterialCost(int serviceId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT SUM(нр.[Норма расхода] * 100) -- Упрощенный расчет стоимости материалов
                                   FROM Нормы_расхода_материалов нр
                                   WHERE нр.ID_услуги = @ServiceId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        connection.Open();
                        var result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private decimal CalculateLaborCost(int serviceId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT [Минимальная стоимость для партнера] * 0.3 
                                   FROM Услуги 
                                   WHERE ID_услуги = @ServiceId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        connection.Open();
                        var result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public string GetServiceName(int serviceId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT [Наименование услуги] FROM Услуги WHERE ID_услуги = @ServiceId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        connection.Open();
                        var result = command.ExecuteScalar();
                        return result != null ? result.ToString() : "Услуга не найдена";
                    }
                }
            }
            catch (Exception)
            {
                return "Ошибка загрузки";
            }
        }
    }
}