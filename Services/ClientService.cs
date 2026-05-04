using BackendApi.Data;
using BackendApi.Models;
using MongoDB.Driver;

namespace BackendApi.Services;

public class ClientService
{
    private readonly IMongoCollection<Client> _collection;

    public ClientService(MongoDbContext context)
    {
        _collection = context.Clients;
    }

    // GET ALL
    public async Task<List<Client>> GetAllAsync()
    {
        try
        {
            return await _collection.Find(_ => true).ToListAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetAllAsync Error: {ex.Message}");
            return new List<Client>();
        }
    }

    // GET BY ID
    public async Task<Client?> GetByIdAsync(string id)
    {
        try
        {
            return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetByIdAsync Error: {ex.Message}");
            return null;
        }
    }

    // CREATE
    public async Task<Client?> CreateAsync(Client client)
    {
        try
        {
            await _collection.InsertOneAsync(client);
            return client;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CreateAsync Error: {ex.Message}");
            return null;
        }
    }

    // UPDATE
    public async Task<bool> UpdateAsync(string id, Client updatedClient)
    {
        try
        {
            var result = await _collection.ReplaceOneAsync(
                x => x.Id == id,
                updatedClient
            );

            return result.ModifiedCount > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"UpdateAsync Error: {ex.Message}");
            return false;
        }
    }

    // DELETE
    public async Task<bool> DeleteAsync(string id)
    {
        try
        {
            var result = await _collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DeleteAsync Error: {ex.Message}");
            return false;
        }
    }
}