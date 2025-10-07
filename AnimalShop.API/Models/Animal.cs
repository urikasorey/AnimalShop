namespace AnimalShop.API.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Age { get; set; }
        public string Description { get; set; } = string.Empty;
        
        // Main image (for backward compatibility)
        public string ImageUrl { get; set; } = string.Empty;
        
        // Multiple images support (JSON array of URLs)
        public string? Images { get; set; }
        
        public int Stock { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
