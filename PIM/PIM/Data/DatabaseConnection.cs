using Npgsql;
using PIM.Data.Queries;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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

    public async Task<List<T>> ExecuteQueryAsync<T>(QueryBase query)
    {
        using NpgsqlCommand command = new NpgsqlCommand(query.GetQuery(), connection);

        foreach (var param in query.GetParamaters())
        {
            command.Parameters.AddWithValue(param.Key, param.Value);
        }


        List<T> resultSet = new List<T>();
        
        using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

        try
        {
            while (await reader.ReadAsync())
            {
                T record = (T)query.MapFromReader(reader);
                resultSet.Add(record);
            }
        } catch (InvalidCastException e)
        {
            throw new Exception($"Type; {typeof(T)} cannot be mapped to by {query.GetType()}");
        }
        return resultSet;
    }

    public async Task<bool> ExecuteQueryAsync(QueryBase query)
    {
        using NpgsqlCommand command = new NpgsqlCommand(query.GetQuery(), connection);

        foreach (var param in query.GetParamaters())
        {
            command.Parameters.AddWithValue(param.Key, param.Value);
        }


        int changedRows = await command.ExecuteNonQueryAsync();
        return changedRows > 0;
    }
}
