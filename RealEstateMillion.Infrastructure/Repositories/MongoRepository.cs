using MongoDB.Driver;
using RealEstateMillion.Domain.Common;
using RealEstateMillion.Domain.Entities;
using System.Linq.Expressions;

namespace RealEstateMillion.Infrastructure.Repositories;

public class MongoRepository<T> : IRepository<T> where T : IEntity
{
    private readonly IMongoCollection<T> _collection;

    public MongoRepository(IMongoDatabase db)
    {
        string collectionName = typeof(T).Name switch
        {
            nameof(Property) => "Properties",
            nameof(Owner) => "Owners",
            nameof(PropertyImage) => "PropertyImages",
            nameof(PropertyTrace) => "PropertyTraces",
            _ => throw new InvalidOperationException($"Collection name not configured for type {typeof(T).Name}")
        };

        _collection = db.GetCollection<T>(collectionName)
            ?? throw new ArgumentNullException(nameof(_collection), $"Collection '{collectionName}' not found in database.");
    }


    public Task CreateAsync(T entity) => _collection.InsertOneAsync(entity);

    public async Task<IReadOnlyCollection<T>> GetAllAsync() =>
        await _collection.Find(Builders<T>.Filter.Empty).ToListAsync();

    public async Task<IReadOnlyCollection<T>> GetAllAsync(Expression<Func<T, bool>> filter) =>
        await _collection.Find(filter).ToListAsync();

    public async Task<T?> GetAsync(Guid id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task<T?> GetAsync(Expression<Func<T, bool>> filter) =>
        await _collection.Find(filter).FirstOrDefaultAsync();

    public Task UpdateAsync(T entity) =>
        _collection.ReplaceOneAsync(x => x.Id == entity.Id, entity);

    public Task RemoveAsync(Guid id) =>
        _collection.DeleteOneAsync(x => x.Id == id);
    public async Task<IReadOnlyCollection<T>> GetAllAsync(FilterDefinition<T> filter) =>
    await _collection.Find(filter).ToListAsync();

}
