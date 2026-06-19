using BudgetTrack.Models;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace BudgetTrack.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        string databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "budgettrack.db");
        _connectionString = $"Data Source={databasePath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = """
            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                OperationType TEXT NOT NULL,
                Category TEXT NOT NULL,
                Amount REAL NOT NULL,
                OperationDate TEXT NOT NULL,
                Description TEXT NOT NULL
            );
            """;

        using SqliteCommand command = new SqliteCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public List<BudgetTransaction> GetAll()
    {
        List<BudgetTransaction> transactions = new List<BudgetTransaction>();

        using SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = """
            SELECT Id, OperationType, Category, Amount, OperationDate, Description
            FROM Transactions
            ORDER BY OperationDate DESC, Id DESC;
            """;

        using SqliteCommand command = new SqliteCommand(sql, connection);
        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            transactions.Add(new BudgetTransaction
            {
                Id = reader.GetInt32(0),
                OperationType = reader.GetString(1),
                Category = reader.GetString(2),
                Amount = Convert.ToDecimal(reader.GetDouble(3), CultureInfo.InvariantCulture),
                OperationDate = DateTime.Parse(reader.GetString(4)),
                Description = reader.GetString(5)
            });
        }

        return transactions;
    }

    public void Add(BudgetTransaction transaction)
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = """
            INSERT INTO Transactions (OperationType, Category, Amount, OperationDate, Description)
            VALUES (@OperationType, @Category, @Amount, @OperationDate, @Description);
            """;

        using SqliteCommand command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@OperationType", transaction.OperationType);
        command.Parameters.AddWithValue("@Category", transaction.Category);
        command.Parameters.AddWithValue("@Amount", Convert.ToDouble(transaction.Amount));
        command.Parameters.AddWithValue("@OperationDate", transaction.OperationDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@Description", transaction.Description);

        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "DELETE FROM Transactions WHERE Id = @Id;";

        using SqliteCommand command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        command.ExecuteNonQuery();
    }

    public void DeleteAll()
    {
        using SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "DELETE FROM Transactions;";

        using SqliteCommand command = new SqliteCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}