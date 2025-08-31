using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OrderManagement.Core.Interfaces;
using OrderManagement.Core.Models;
using OrderManagement.Core.Services;

namespace OrderManagement.UnitTests
{
    [TestClass]
    public class OrderServiceUnitTests
    {
        private Mock<IOrderRepository> _mockOrderRepository;
        private Mock<IProductRepository> _mockProductRepository;
        private OrderService _orderService;
        private Product _testProduct1;
        private Product _testProduct2;
        private Order _testOrder;

        [TestInitialize]
        public void Setup()
        {
            _mockOrderRepository = new Mock<IOrderRepository>();
            _mockProductRepository = new Mock<IProductRepository>();
            _orderService = new OrderService(_mockOrderRepository.Object, _mockProductRepository.Object);

            // Setup test data
            _testProduct1 = new Product { Id = 1, Name = "Product A", Price = 10.50m };
            _testProduct2 = new Product { Id = 2, Name = "Product B", Price = 15.75m };
            
            _testOrder = new Order 
            { 
                Id = 1, 
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                OrderItems = new List<OrderItem>()
            };
        }

        #region CreateOrderAsync Tests

        [TestMethod]
        public async Task CreateOrderAsync_WithValidOrder_ShouldReturnCreatedOrder()
        {
            // Arrange
            var orderItem = new OrderItem 
            { 
                ProductId = 1, 
                Quantity = 2 
            };
            _testOrder.OrderItems.Add(orderItem);

            _mockProductRepository.Setup(x => x.GetProductByIdAsync(1))
                .ReturnsAsync(_testProduct1);
            _mockOrderRepository.Setup(x => x.CreateOrderAsync(_testOrder))
                .ReturnsAsync(_testOrder);

            // Act
            var result = await _orderService.CreateOrderAsync(_testOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(_testOrder.Id, result.Id);
            Assert.AreEqual(1, result.OrderItems.Count);
            _mockProductRepository.Verify(x => x.GetProductByIdAsync(1), Times.Once);
            _mockOrderRepository.Verify(x => x.CreateOrderAsync(_testOrder), Times.Once);
        }

        [TestMethod]
        public async Task CreateOrderAsync_WithNullOrder_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsExceptionAsync<ArgumentNullException>(
                () => _orderService.CreateOrderAsync(null!));
        }

        [TestMethod]
        public async Task CreateOrderAsync_WithInvalidProduct_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var orderItem = new OrderItem 
            { 
                ProductId = 999, // Non-existent product
                Quantity = 1 
            };
            _testOrder.OrderItems.Add(orderItem);

            _mockProductRepository.Setup(x => x.GetProductByIdAsync(999))
                .ReturnsAsync((Product?)null);

            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.CreateOrderAsync(_testOrder));
            
            Assert.AreEqual("Product with ID 999 not found", exception.Message);
        }

        #endregion

        #region AddProductToOrderAsync Tests

        [TestMethod]
        public async Task AddProductToOrderAsync_NewProduct_ShouldAddProductToOrder()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);
            _mockProductRepository.Setup(x => x.GetProductByIdAsync(1))
                .ReturnsAsync(_testProduct1);
            _mockOrderRepository.Setup(x => x.UpdateOrderAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            // Act
            var result = await _orderService.AddProductToOrderAsync(1, 1, 3);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.OrderItems.Count);
            Assert.AreEqual(1, result.OrderItems.First().ProductId);
            Assert.AreEqual(3, result.OrderItems.First().Quantity);
            _mockOrderRepository.Verify(x => x.UpdateOrderAsync(It.IsAny<Order>()), Times.Once);
        }

        [TestMethod]
        public async Task AddProductToOrderAsync_ExistingProduct_ShouldAddQuantityToExisting()
        {
            // Arrange
            var existingItem = new OrderItem 
            { 
                ProductId = 1, 
                Product = _testProduct1,
                Quantity = 2 
            };
            _testOrder.OrderItems.Add(existingItem);

            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);
            _mockProductRepository.Setup(x => x.GetProductByIdAsync(1))
                .ReturnsAsync(_testProduct1);
            _mockOrderRepository.Setup(x => x.UpdateOrderAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            // Act
            var result = await _orderService.AddProductToOrderAsync(1, 1, 3);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.OrderItems.Count);
            Assert.AreEqual(5, result.OrderItems.First().Quantity); // 2 + 3 = 5
            _mockOrderRepository.Verify(x => x.UpdateOrderAsync(It.IsAny<Order>()), Times.Once);
        }

        [TestMethod]
        public async Task AddProductToOrderAsync_WithZeroQuantity_ShouldThrowArgumentException()
        {
            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => _orderService.AddProductToOrderAsync(1, 1, 0));
            
            Assert.AreEqual("Quantity must be greater than 0 (Parameter 'quantity')", exception.Message);
        }

        [TestMethod]
        public async Task AddProductToOrderAsync_WithNonExistentOrder_ShouldThrowInvalidOperationException()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(999))
                .ReturnsAsync((Order?)null);

            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.AddProductToOrderAsync(999, 1, 1));
            
            Assert.AreEqual("Order with ID 999 not found", exception.Message);
        }

        [TestMethod]
        public async Task AddProductToOrderAsync_WithNonExistentProduct_ShouldThrowInvalidOperationException()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);
            _mockProductRepository.Setup(x => x.GetProductByIdAsync(999))
                .ReturnsAsync((Product?)null);

            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.AddProductToOrderAsync(1, 999, 1));
            
            Assert.AreEqual("Product with ID 999 not found", exception.Message);
        }

        #endregion

        #region UpdateProductQuantityAsync Tests

        [TestMethod]
        public async Task UpdateProductQuantityAsync_ValidUpdate_ShouldUpdateQuantity()
        {
            // Arrange
            var existingItem = new OrderItem 
            { 
                ProductId = 1, 
                Product = _testProduct1,
                Quantity = 2 
            };
            _testOrder.OrderItems.Add(existingItem);

            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);
            _mockOrderRepository.Setup(x => x.UpdateOrderAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            // Act
            var result = await _orderService.UpdateProductQuantityAsync(1, 1, 5);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(5, result.OrderItems.First().Quantity);
            _mockOrderRepository.Verify(x => x.UpdateOrderAsync(It.IsAny<Order>()), Times.Once);
        }

        [TestMethod]
        public async Task UpdateProductQuantityAsync_ProductNotInOrder_ShouldThrowInvalidOperationException()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);

            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.UpdateProductQuantityAsync(1, 1, 5));
            
            Assert.AreEqual("Product with ID 1 not found in order 1", exception.Message);
        }

        #endregion

        #region RemoveProductFromOrderAsync Tests

        [TestMethod]
        public async Task RemoveProductFromOrderAsync_ExistingProduct_ShouldRemoveProduct()
        {
            // Arrange
            var existingItem = new OrderItem 
            { 
                ProductId = 1, 
                Product = _testProduct1,
                Quantity = 2 
            };
            _testOrder.OrderItems.Add(existingItem);

            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);
            _mockOrderRepository.Setup(x => x.UpdateOrderAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            // Act
            var result = await _orderService.RemoveProductFromOrderAsync(1, 1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.OrderItems.Count);
            _mockOrderRepository.Verify(x => x.UpdateOrderAsync(It.IsAny<Order>()), Times.Once);
        }

        [TestMethod]
        public async Task RemoveProductFromOrderAsync_NonExistentProduct_ShouldReturnOrderUnchanged()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);

            // Act
            var result = await _orderService.RemoveProductFromOrderAsync(1, 999);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.OrderItems.Count);
            _mockOrderRepository.Verify(x => x.UpdateOrderAsync(It.IsAny<Order>()), Times.Never);
        }

        #endregion

        #region GetAllOrdersAsync Tests

        [TestMethod]
        public async Task GetAllOrdersAsync_ShouldReturnAllOrders()
        {
            // Arrange
            var orders = new List<Order> { _testOrder };
            _mockOrderRepository.Setup(x => x.GetAllOrdersAsync())
                .ReturnsAsync(orders);

            // Act
            var result = await _orderService.GetAllOrdersAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(_testOrder.Id, result.First().Id);
            _mockOrderRepository.Verify(x => x.GetAllOrdersAsync(), Times.Once);
        }

        #endregion

        #region GetOrderByIdAsync Tests

        [TestMethod]
        public async Task GetOrderByIdAsync_ExistingOrder_ShouldReturnOrder()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(1))
                .ReturnsAsync(_testOrder);

            // Act
            var result = await _orderService.GetOrderByIdAsync(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(_testOrder.Id, result.Id);
            _mockOrderRepository.Verify(x => x.GetOrderByIdAsync(1), Times.Once);
        }

        [TestMethod]
        public async Task GetOrderByIdAsync_NonExistentOrder_ShouldReturnNull()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.GetOrderByIdAsync(999))
                .ReturnsAsync((Order?)null);

            // Act
            var result = await _orderService.GetOrderByIdAsync(999);

            // Assert
            Assert.IsNull(result);
            _mockOrderRepository.Verify(x => x.GetOrderByIdAsync(999), Times.Once);
        }

        #endregion

        #region DeleteOrderAsync Tests

        [TestMethod]
        public async Task DeleteOrderAsync_ExistingOrder_ShouldReturnTrue()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.DeleteOrderAsync(1))
                .ReturnsAsync(true);

            // Act
            var result = await _orderService.DeleteOrderAsync(1);

            // Assert
            Assert.IsTrue(result);
            _mockOrderRepository.Verify(x => x.DeleteOrderAsync(1), Times.Once);
        }

        [TestMethod]
        public async Task DeleteOrderAsync_NonExistentOrder_ShouldReturnFalse()
        {
            // Arrange
            _mockOrderRepository.Setup(x => x.DeleteOrderAsync(999))
                .ReturnsAsync(false);

            // Act
            var result = await _orderService.DeleteOrderAsync(999);

            // Assert
            Assert.IsFalse(result);
            _mockOrderRepository.Verify(x => x.DeleteOrderAsync(999), Times.Once);
        }

        #endregion
    }
}
