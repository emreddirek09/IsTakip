using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore; 

namespace IsTakip.Context
{
    public class AutoMigrate : IAutoMigrate
    {
        public async Task DbMigrationAsync(bool aktif)
        {
            if (aktif)
            {
                using (var context = new Context.IsTakipDbContext())
                {

                    await context.Database.MigrateAsync();
                }
            }
         
        }
        static void Main()
        { 

            string connectionString = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

            // Kontrol etmek istediğiniz veritabanı adı
            string targetDatabase = "TestVeritabani";

            bool exists = CheckDatabaseExists(connectionString, targetDatabase);

            if (exists)
            {
                Console.WriteLine($"Evet, '{targetDatabase}' isimli veritabanı mevcut.");
            }
            else
            {
                Console.WriteLine($"Hayır, '{targetDatabase}' isimli veritabanı bulunamadı.");
            }
        }
        private static bool CheckDatabaseExists(string connectionString, string dbName)
        { 
            string query = "SELECT COUNT(*) FROM sys.databases WHERE name = @dbName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                { 
                    command.Parameters.AddWithValue("@dbName", dbName);

                    try
                    {
                        connection.Open();
                        // Sorgu sonucu dönen sayıyı alıyoruz (0 veya 1)
                        int count = Convert.ToInt32(command.ExecuteScalar());

                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Hata oluştu: " + ex.Message);
                        return false;
                    }
                }
            }
        }
    }
}
