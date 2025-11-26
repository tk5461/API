using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace lessoon1.Models
{
    public class users
    {
        [Key]
        public int userId { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
    } 
}
