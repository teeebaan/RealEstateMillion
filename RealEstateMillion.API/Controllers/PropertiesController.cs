using Microsoft.AspNetCore.Mvc;
using RealEstateMillion.Domain.Entities;

namespace RealEstateMillion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly IRepository<Property> _repository;

    public PropertiesController(IPropertyService propertyService, IRepository<Property> repository)
    {
        _propertyService = propertyService;
        _repository = repository;
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetFiltered(
        [FromQuery] string? name,
        [FromQuery] string? address,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var result = await _propertyService.GetFilteredAsync(name, address, minPrice, maxPrice);
        return Ok(result);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var properties = await _repository.GetAllAsync();
        return Ok(properties);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var prop = await _repository.GetAsync(id);
        if (prop == null)
            return NotFound();

        return Ok(prop);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Property newProperty)
    {
        if (newProperty == null)
            return BadRequest("Propiedad inválida.");

        if (newProperty.Id == Guid.Empty)
            newProperty.Id = Guid.NewGuid();

        await _repository.CreateAsync(newProperty);
        return CreatedAtAction(nameof(GetById), new { id = newProperty.Id }, newProperty);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Property updated)
    {
        var existing = await _repository.GetAsync(id);
        if (existing == null)
            return NotFound();

        updated.Id = id; 
        await _repository.UpdateAsync(updated);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _repository.GetAsync(id);
        if (existing == null)
            return NotFound();

        await _repository.RemoveAsync(id);
        return NoContent();
    }
}
