using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PIM;

// Klassen tager sig af databaseforbindelse / sql
public static class Authentication
{
    private const string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=Password;Database=postgres";


    public static async Task<NpgsqlConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    // Slet en bruger fra databasen
    public static async Task DeleteUserAsync(string user)
    {
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("DELETE FROM users WHERE username = @user", connection);
        command.Parameters.AddWithValue("@user", user);
        await command.ExecuteNonQueryAsync();
    }

    // Hent alle brugernavne fra databasen
    public static async Task<List<string>> GetAllUsersAsync()
    {
        var users = new List<string>();
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("SELECT username FROM users", connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            users.Add(reader.GetString(0));
        }

        return users;
    }

    // Hent alle passwords fra databasen
    public static async Task<List<string>> GetAllPasswordsAsync()
    {
        var passwords = new List<string>();
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("SELECT password FROM users", connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            passwords.Add(reader.GetString(0));
        }

        return passwords;
    }
    
    public static async Task InsertUserAsync(string username, string password)
    {
        using var connection = await GetConnectionAsync();
        using var command = new NpgsqlCommand("INSERT INTO users (username, password) VALUES (@username, @password)", connection);
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@password", password);
        await command.ExecuteNonQueryAsync();
    }

}
