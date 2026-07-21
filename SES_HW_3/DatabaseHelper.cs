using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SES_HW_3.Server
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            _connectionString = @"Data Source = (localdb)\MSSQLLocalDB;Initial Catalog = Animal; Integrated Security = True; Connect Timeout = 30; Encrypt=True;Trust Server Certificate=False;Application Intent = ReadWrite; Multi Subnet Failover=False;Command Timeout = 30";
        }

        public async Task InitializeDatabaseAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                string createTableQuery = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Animals')
                    BEGIN
                        CREATE TABLE Animals (
                            Id INT PRIMARY KEY,
                            Name NVARCHAR(100) NOT NULL,
                            Species NVARCHAR(100) NOT NULL,
                            Age INT NOT NULL,
                            Weight FLOAT NOT NULL,
                            DateAdded DATETIME NOT NULL
                        )
                    END";

                using var command = new SqlCommand(createTableQuery, connection);
                await command.ExecuteNonQueryAsync();

                Console.WriteLine("База данных и таблица инициализированы");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
                throw;
            }
        }

        public async Task SaveAnimalAsync(Animal animal)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                string checkQuery = "SELECT COUNT(*) FROM Animals WHERE Id = @Id";
                using var checkCommand = new SqlCommand(checkQuery, connection);
                checkCommand.Parameters.AddWithValue("@Id", animal.Id);

                int count = (int)await checkCommand.ExecuteScalarAsync();

                if (count > 0)
                {
                    string updateQuery = @"
                        UPDATE Animals 
                        SET Name = @Name, Species = @Species, Age = @Age, 
                            Weight = @Weight, DateAdded = @DateAdded
                        WHERE Id = @Id";

                    using var updateCommand = new SqlCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@Id", animal.Id);
                    updateCommand.Parameters.AddWithValue("@Name", animal.Name);
                    updateCommand.Parameters.AddWithValue("@Species", animal.Species);
                    updateCommand.Parameters.AddWithValue("@Age", animal.Age);
                    updateCommand.Parameters.AddWithValue("@Weight", animal.Weight);
                    updateCommand.Parameters.AddWithValue("@DateAdded", animal.DateAdded);

                    await updateCommand.ExecuteNonQueryAsync();
                    Console.WriteLine($"Обновлена запись о животном с ID {animal.Id}");
                }
                else
                {
                    string insertQuery = @"
                        INSERT INTO Animals (Id, Name, Species, Age, Weight, DateAdded)
                        VALUES (@Id, @Name, @Species, @Age, @Weight, @DateAdded)";

                    using var insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.AddWithValue("@Id", animal.Id);
                    insertCommand.Parameters.AddWithValue("@Name", animal.Name);
                    insertCommand.Parameters.AddWithValue("@Species", animal.Species);
                    insertCommand.Parameters.AddWithValue("@Age", animal.Age);
                    insertCommand.Parameters.AddWithValue("@Weight", animal.Weight);
                    insertCommand.Parameters.AddWithValue("@DateAdded", animal.DateAdded);

                    await insertCommand.ExecuteNonQueryAsync();
                    Console.WriteLine($"Сохранено новое животное: {animal.Name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения в БД: {ex.Message}");
                throw;
            }
        }
    }
}