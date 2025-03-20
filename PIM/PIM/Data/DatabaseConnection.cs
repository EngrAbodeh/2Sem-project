using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tmds.DBus.Protocol;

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
    public async Task<bool> Start()
    {
        if (connection is not null)
        {
            throw new Exception("Already started connected. Stop connection before restarting");
        }

        connection = await GetConnectionAsync();

        return true;

    }
    public async Task<bool> Disconnect()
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
}
