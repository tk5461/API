using lessoon1.Validation;
using System.ComponentModel.DataAnnotations;

namespace lessoon1.Models
{
    public class Category
    {
        [Required]
        public int categoryId { get; set; }
        [MinLength(3)]
        public string title { get; set; }
        ICollection<Product> products { get; set; } = new List<Product>();
    }
}

