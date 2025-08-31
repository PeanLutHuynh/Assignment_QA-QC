using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Core.Models
{
    /// <summary>
    /// Model đại diện cho một item trong order (Product + Quantity)
    /// </summary>
    public class OrderItem
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
        
        /// <summary>
        /// Tổng giá trị của item này (Price * Quantity)
        /// </summary>
        public decimal TotalPrice => Product?.Price * Quantity ?? 0;
    }
}
