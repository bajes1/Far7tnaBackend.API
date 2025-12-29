using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;

        public string? Slug { get; set; }
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public Guid? ParentId { get; set; }
        public Category? Parent { get; set; }
        public ICollection<Category> Children { get; set; } = new List<Category>();

        // Optional relationships
        public ICollection<Service>? Services { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
