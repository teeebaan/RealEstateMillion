namespace RealEstateMillion.Application.DTOs;



public class PropertyListDto
{
    public Guid Id { get; set; }
    public Guid IdOwner { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? FirstImageUrl { get; set; }
}