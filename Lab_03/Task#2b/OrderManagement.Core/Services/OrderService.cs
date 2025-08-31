using OrderManagement.Core.Interfaces;
using OrderManagement.Core.Models;

namespace OrderManagement.Core.Services
{
    /// <summary>
    /// Service để quản lý các thao tác với Order
    /// </summary>
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        /// <summary>
        /// Tạo mới một Order
        /// </summary>
        public async Task<Order> CreateOrderAsync(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            // Validate products exist
            foreach (var item in order.OrderItems)
            {
                var product = await _productRepository.GetProductByIdAsync(item.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Product with ID {item.ProductId} not found");
                
                item.Product = product;
            }

            return await _orderRepository.CreateOrderAsync(order);
        }

        /// <summary>
        /// Thêm product vào Order. Nếu product đã tồn tại thì cộng dồn quantity
        /// </summary>
        public async Task<Order> AddProductToOrderAsync(int orderId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0", nameof(quantity));

            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            var product = await _productRepository.GetProductByIdAsync(productId);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {productId} not found");

            // Kiểm tra xem product đã có trong order chưa
            var existingItem = order.OrderItems.FirstOrDefault(item => item.ProductId == productId);
            
            if (existingItem != null)
            {
                // Nếu đã tồn tại, cộng dồn quantity
                existingItem.Quantity += quantity;
            }
            else
            {
                // Nếu chưa tồn tại, thêm mới
                var newItem = new OrderItem
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Product = product,
                    Quantity = quantity
                };
                order.OrderItems.Add(newItem);
            }

            return await _orderRepository.UpdateOrderAsync(order);
        }

        /// <summary>
        /// Cập nhật quantity của một product trong order
        /// </summary>
        public async Task<Order> UpdateProductQuantityAsync(int orderId, int productId, int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0", nameof(newQuantity));

            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            var existingItem = order.OrderItems.FirstOrDefault(item => item.ProductId == productId);
            if (existingItem == null)
                throw new InvalidOperationException($"Product with ID {productId} not found in order {orderId}");

            existingItem.Quantity = newQuantity;
            return await _orderRepository.UpdateOrderAsync(order);
        }

        /// <summary>
        /// Xóa một product khỏi order
        /// </summary>
        public async Task<Order> RemoveProductFromOrderAsync(int orderId, int productId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            var itemToRemove = order.OrderItems.FirstOrDefault(item => item.ProductId == productId);
            if (itemToRemove != null)
            {
                order.OrderItems.Remove(itemToRemove);
                return await _orderRepository.UpdateOrderAsync(order);
            }

            return order; // Không có gì để xóa
        }

        /// <summary>
        /// Lấy tất cả Orders
        /// </summary>
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

        /// <summary>
        /// Lấy Order theo ID
        /// </summary>
        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _orderRepository.GetOrderByIdAsync(id);
        }

        /// <summary>
        /// Xóa Order
        /// </summary>
        public async Task<bool> DeleteOrderAsync(int id)
        {
            return await _orderRepository.DeleteOrderAsync(id);
        }
    }
}
