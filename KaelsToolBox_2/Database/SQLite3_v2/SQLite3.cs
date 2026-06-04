using Microsoft.Data.Sqlite;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaelsToolBox_2.Database.SQLite3_v2;

public class SQLite3 : IDatabase
{
    private static readonly object Lock = new();

    private readonly SqliteConnection db;
    private readonly string tableName;

    public SQLite3(string DBFilePath, string TableName, DatabaseItem TemplateItem)
    {
        db = new($"Data Source={DBFilePath}");
        tableName = TableName;
        TableHeaders = GetTableHeaders(TemplateItem);

        RunCommand_NonQuery($"CREATE TABLE IF NOT EXISTS \"{tableName}\"({TableHeaders})");
    }

    private static string GetTableHeaders(DatabaseItem item)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("[ID] TEXT PRIMARY KEY,");
        sb.Append("[CreatedAt] BLOB,");
        sb.Append("[IsDeleted] NUMERIC,");
        sb.Append("[Changes] BLOB,");

        foreach (var prop in item.Properties)
        {
            sb.Append($"[{prop.Name}]");
            foreach (var arg in prop.Arguments)
            {
                sb.Append($" {arg}");
            }
            sb.Append(',');
        }

        // [..^1] removes last character, the ',' in this instance
        return sb.ToString()[..^1];
    }
    string TableHeaders { get; init; } = string.Empty;

    private void RunCommand_NonQuery(string command)
    {
        lock (Lock)
        {
            try
            {
                // Insure Opening from closed state, else error
                if (db.State == ConnectionState.Closed) db.Open();
                else throw new Exception("DB not open or closed!");

                // run the command
                new SqliteCommand(command).ExecuteNonQuery();

                // Close once done for thread-safe-ness
                db.Close();
            }
            catch (Exception e)
            {
                throw new Exception($"Error when running NonQuery command \"{command}\" | error text - | {e.Message}");
            }
        }
    }

    private void RunCommand_Query(string command)
    {
        lock (Lock)
        {
            try
            {
                // Insure Opening from closed state, else error
                if (db.State == ConnectionState.Closed) db.Open();
                else throw new Exception("DB not open or closed!");

                // run the command
                using (var reader = new SqliteCommand(command).ExecuteReader())
                {
                    while (reader.HasRows)
                    {
                        var row = reader.Read();
                    }
                }


                // Close once done for thread-safe-ness
                db.Close();
            }
            catch (Exception e)
            {
                throw new Exception($"Error when running NonQuery command \"{command}\" | error text - | {e.Message}");
            }
        }
    }

    public void Add(DatabaseItem Item)
    {
        
    }

    public void Update(DatabaseItem item)
    {
        
    }

    public DatabaseItem? Get(string ID)
    {
        throw new NotImplementedException();
    }

    public List<DatabaseItem> GetAll(bool GetDeleted = false)
    {
        throw new NotImplementedException();
    }
}
