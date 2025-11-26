using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lessoon1.Models
{
    public class Orders
    {
        [Key]
        public int orderId { get; set; }        
        public int userId { get; set; }
        [ForeignKey("userId")]
        public users? user { get; set; }
        public int productId { get; set; }        
        [ForeignKey("Id")]
        public Product? product { get; set; }
    }
}
