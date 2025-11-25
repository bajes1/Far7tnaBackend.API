using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Api.Domain.Entities
{
    public class Category : BaseEntity
    {
       // public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Slug { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        // ربطات اختيارية
        public ICollection<Service>? Services { get; set; }
        public ICollection<Product>? Products { get; set; }
    }

}
