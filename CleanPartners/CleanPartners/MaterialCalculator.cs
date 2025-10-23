using System;
using System.Data.SqlClient;

namespace CleanPartners
{
    public class MaterialCalculator
    {
        private string connectionString = @"Data Source=DESKTOP-VQ2LVVF;Initial Catalog=CleanPlanetPartners2;Integrated Security=True";

        public int CalculateMaterialRequirement(string serviceType, string materialType, int serviceCount, double serviceParameter)
        {
            try
            {
                if (serviceCount <= 0 || serviceParameter <= 0) return -1;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string serviceQuery = "SELECT [Коэффициент сложности услуги] FROM Типы_услуг WHERE [Тип услуги] = @ServiceType";
                    double serviceCoefficient;
                    using (SqlCommand serviceCommand = new SqlCommand(serviceQuery, connection))
                    {
                        serviceCommand.Parameters.AddWithValue("@ServiceType", serviceType);
                        var result = serviceCommand.ExecuteScalar();
                        if (result == null || result == DBNull.Value) return -1;
                        serviceCoefficient = Convert.ToDouble(result);
                    }

                    string materialQuery = "SELECT [Процент перерасхода материала] FROM Типы_материалов WHERE [Тип материала] = @MaterialType";
                    double wastePercentage;
                    using (SqlCommand materialCommand = new SqlCommand(materialQuery, connection))
                    {
                        materialCommand.Parameters.AddWithValue("@MaterialType", materialType);
                        var result = materialCommand.ExecuteScalar();
                        if (result == null || result == DBNull.Value) return -1;
                        wastePercentage = Convert.ToDouble(result);
                    }

                    double materialPerService = serviceParameter * serviceCoefficient;
                    double totalMaterial = (materialPerService * serviceCount) * (1 + wastePercentage);
                    return (int)Math.Ceiling(totalMaterial);
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }
    }
}