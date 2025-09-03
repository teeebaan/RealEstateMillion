using RealEstateMillion.Application.DTOs;

public interface IPropertyService
{
    Task<List<PropertyListDto>> GetFilteredAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
}