using MongoDB.Bson;
using MongoDB.Driver;
using RealEstateMillion.Application.DTOs;
namespace RealEstateMillion.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly IRepository<Property> _repository;

    public PropertyService(IRepository<Property> repository)
    {
        _repository = repository;
    }
    public async Task<List<PropertyListDto>> GetFilteredAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();

        if (!string.IsNullOrEmpty(name))
            filters.Add(filterBuilder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"))); 

        if (!string.IsNullOrEmpty(address))
            filters.Add(filterBuilder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));

        if (minPrice.HasValue)
            filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));

        if (maxPrice.HasValue)
            filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));

        var combinedFilter = filters.Any() ? filterBuilder.And(filters) : FilterDefinition<Property>.Empty;

        var properties = await _repository.GetAllAsync(combinedFilter);

        return properties.Select(p => new PropertyListDto
        {
            Id = p.Id,
            Name = p.Name,
            Address = p.Address,
            Price = p.Price,
            IdOwner = p.IdOwner,
            FirstImageUrl = p.Images.FirstOrDefault(i => i.Enabled)?.File
        }).ToList();
    }
}
