using MongoDB.Driver;

namespace mongodb.test;

public class MongoService
{
    private readonly IMongoCollection<Person> _collection;

    public MongoService()
    {
        var client = new MongoClient("mongodb://root:rootpassword@localhost:27017");
        var database = client.GetDatabase("TestDb");
        _collection = database.GetCollection<Person>("People");
    }

    public async Task CreateAsync(Person person) =>
        await _collection.InsertOneAsync(person);

    public async Task<List<Person>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task<Person?> GetByIdAsync(string id) =>
        await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(string id, Person updated) =>
        await _collection.ReplaceOneAsync(p => p.Id == id, updated);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(p => p.Id == id);
}
