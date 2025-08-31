using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Core.Models
{
    /// <summary>
    /// Model đại diện cho một đơn hàng
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public string CustomerName { get; set; } = string.Empty;
        
        public string CustomerEmail { get; set; } = string.Empty;
        
        // Navigation property
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        
        /// <summary>
        /// Tổng giá trị đơn hàng
        /// </summary>
        public decimal TotalPrice => OrderItems?.Sum(item => item.TotalPrice) ?? 0;
        
        /// <summary>
        /// Tổng số lượng sản phẩm trong đơn hàng
        /// </summary>
        public int TotalQuantity => OrderItems?.Sum(item => item.Quantity) ?? 0;
    }
}
