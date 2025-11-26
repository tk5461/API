using System.ComponentModel.DataAnnotations.Schema;

namespace lessoon1.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? prodName { get; set; } = string.Empty;
        public string? prodDescription { get; set; } = string.Empty;
        public int? cost { get; set; }

        public int? categoryId { get; set; }
        
        [ForeignKey("categoryId")]
        public Category? category { get; set; }
    }
}


