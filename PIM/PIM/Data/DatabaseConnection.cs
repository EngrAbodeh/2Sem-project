using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tmds.DBus.Protocol;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PIM.Data;
public class DatabaseConnection
{
    string constr;
    NpgsqlConnection? connection;
       
    public DatabaseConnection(string constr)
    {
        this.constr = constr;
    }
    async Task<NpgsqlConnection> GetConnectionAsync()
    {
        NpgsqlConnection conn = new NpgsqlConnection(constr);
        await conn.OpenAsync();
        return conn;
    }
    public async Task<bool> StartAsync()
    {
        if (connection is not null)
        {
            throw new Exception("Already started connected. Stop connection before restarting");
        }

        connection = await GetConnectionAsync();

        return true;

    }
    public async Task<bool> StopAsync()
    {

        if (connection is null)
        {
            return true;
        }

        await connection.CloseAsync();
        connection = null;
        return true;

    }

    public bool isConnected()
    {
        return connection is not null;
    }

    public async Task ExecuteQueryAsync(string query, Dictionary<string, object> parameters)
    {
        using NpgsqlCommand command = new NpgsqlCommand(query, connection);

        foreach (var param in parameters)
        {
            command.Parameters.AddWithValue(param.Key, param.Value);
        }

        await command.ExecuteNonQueryAsync();
    }
}
