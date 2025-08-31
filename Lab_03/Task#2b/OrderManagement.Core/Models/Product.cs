using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Core.Models
{
    /// <summary>
    /// Model đại diện cho một sản phẩm
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
        
        public string Description { get; set; } = string.Empty;
        
        // Navigation property
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
