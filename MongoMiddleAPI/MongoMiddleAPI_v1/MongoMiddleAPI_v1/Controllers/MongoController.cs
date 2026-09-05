using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.Json;

namespace MongoMiddleAPI_v1.Controllers;

public class MongoController
{
}

public class MongoConnection
{
    const string DATABASE_NAME = "InvoiceGenerator";

    MongoClient Client { get; init; }

    public MongoConnection(string connectionString)
    {
        connectionString = connectionString == "" ? "mongodb://admin:password@192.168.4.104:27017/" : connectionString; // If empty string, use default string
        Client = new MongoClient(connectionString);
    }

    public bool Ping()
    {
        try
        {
            // Run the 'ping' command
            var result = Client.GetDatabase(DATABASE_NAME).RunCommand<BsonDocument>(new BsonDocument
            {
                {"ping", 1 }
            });

            if (result.Any()) return true;
            else return false;
        }
        catch (Exception)
        {
            return false;
        }
    }

    #region Get

    public List<T> GetFiltered<T>(string[] keys, object[] values) where T : DatabaseItem, new()
    {
        if (keys.Length != values.Length) throw new Exception("uneven number or keys and values when filtering DB");
        if (keys.Length == 0) throw new Exception("No filters, use GetList instead");


        FilterDefinition<T> filter = Builders<T>.Filter.Eq(keys[0], values[0]); // Set first filter combo
        if (keys.Length > 1)
        {
            for (int i = 1; i < keys.Length; i++)
            {
                filter &= Builders<T>.Filter.Eq(keys[i], values[i]); // combine with other filters
            }
        }

        return Client.GetDatabase(DATABASE_NAME).GetCollection<T>(new T().ColectionName()).Find(filter).ToList();
    }

    public List<T> GetList<T>(bool GetDeleted = false) where T : DatabaseItem, new()
    {
        IQueryable<T> everything = Client.GetDatabase(DATABASE_NAME).GetCollection<T>(new T().ColectionName()).AsQueryable();

        if (GetDeleted == false) everything = everything.Where(i => i.Deleted != true);

        return everything.ToList();
    }
    public T Get<T>(Guid Id) where T : DatabaseItem, new()
    {
        var found = Client.GetDatabase(DATABASE_NAME).GetCollection<T>(new T().ColectionName()).Find(t => t.Id == Id).First();

        if (found is T client) return client;
        else throw new Exception($"No {nameof(T)} found with ID == {Id}");
    }
    #endregion

    #region Set
    public void Add<T>(T item) where T : DatabaseItem
    {
        Client.GetDatabase(DATABASE_NAME).GetCollection<T>(item.ColectionName()).InsertOne(item);
    }
    public void AddRange<T>(IEnumerable<T> values) where T : DatabaseItem, new()
    {
        Client.GetDatabase(DATABASE_NAME).GetCollection<T>(new T().ColectionName()).InsertMany(values);
    }
    #endregion

    #region Replace
    public void Replace<T>(T item) where T : DatabaseItem
    {
        Client.GetDatabase(DATABASE_NAME).GetCollection<T>(item.ColectionName()).ReplaceOne(t => t.Id == item.Id, item);
        // TODO : log the changes
    }
    public void ReplaceMany<T>(IEnumerable<T> items) where T : DatabaseItem
    {
        foreach (var item in items) Replace(item);
    }
    #endregion
}
