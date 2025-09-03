
using RealEstateMillion.Domain.Common;

namespace RealEstateMillion.Domain.Entities
{
    public class PropertyTrace : IEntity
    {
        public Guid Id { get; set; }
        public Guid IdProperty { get; set; }
        public DateOnly DateSale { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public decimal Tax { get; set; }
    }
}
