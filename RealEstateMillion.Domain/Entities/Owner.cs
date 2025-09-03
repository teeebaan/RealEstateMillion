
using RealEstateMillion.Domain.Common;

namespace RealEstateMillion.Domain.Entities
{
    public class Owner : IEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Photo { get; set; }
        public DateOnly? Birthday { get; set; }
    }
}
