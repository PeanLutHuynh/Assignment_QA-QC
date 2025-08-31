using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderManagement.Core.Data;
using OrderManagement.Core.Models;
using OrderManagement.Core.Repositories;
using OrderManagement.Core.Services;

namespace OrderManagement.IntegrationTests
{
    [TestClass]
    public class OrderServiceIntegrationTests
    {
        private ApplicationDbContext _context;
        private OrderService _orderService;
        private OrderRepository _orderRepository;
        private ProductRepository _productRepository;

        [TestInitialize]
        public void Setup()
        {
            // Tạo unique database name cho mỗi test để tránh conflict
            var databaseName = $"TestDatabase_{Guid.NewGuid()}";
            
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: databaseName)
                .Options;

            _context = new ApplicationDbContext(options);
            _orderRepository = new OrderRepository(_context);
            _productRepository = new ProductRepository(_context);
            _orderService = new OrderService(_orderRepository, _productRepository);

            // Seed test data
            SeedTestData();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _context.Dispose();
        }

        private void SeedTestData()
        {
            // Thêm test products manually vì seed data trong context không được execute trong InMemory DB
            var product1 = new Product { Id = 1, Name = "Product A", Price = 10.50m, Description = "Description for Product A" };
            var product2 = new Product { Id = 2, Name = "Product B", Price = 15.75m, Description = "Description for Product B" };
            var product3 = new Product { Id = 3, Name = "Product C", Price = 8.25m, Description = "Description for Product C" };

            _context.Products.AddRange(product1, product2, product3);
            _context.SaveChanges();
        }

        #region Basic CRUD Integration Tests

        [TestMethod]
        public async Task CreateOrder_ShouldSaveOrderToDatabase()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Quantity = 2 },
                    new OrderItem { ProductId = 2, Quantity = 1 }
                }
            };

            // Act
            var createdOrder = await _orderService.CreateOrderAsync(order);
            var retrievedOrders = await _orderService.GetAllOrdersAsync();

            // Assert
            Assert.IsNotNull(createdOrder);
            Assert.IsTrue(createdOrder.Id > 0);
            Assert.AreEqual(1, retrievedOrders.Count);
            Assert.AreEqual(2, retrievedOrders[0].OrderItems.Count);
            
            // Verify total price calculation
            var expectedTotal = (10.50m * 2) + (15.75m * 1); // Product A * 2 + Product B * 1
            Assert.AreEqual(expectedTotal, retrievedOrders[0].TotalPrice);
            Assert.AreEqual(3, retrievedOrders[0].TotalQuantity); // 2 + 1
        }

        [TestMethod]
        public async Task AddProductToOrder_NewProduct_ShouldAddSuccessfully()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com"
            };

            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Act
            var updatedOrder = await _orderService.AddProductToOrderAsync(createdOrder.Id, 1, 3);

            // Assert
            Assert.IsNotNull(updatedOrder);
            Assert.AreEqual(1, updatedOrder.OrderItems.Count);
            Assert.AreEqual(1, updatedOrder.OrderItems.First().ProductId);
            Assert.AreEqual(3, updatedOrder.OrderItems.First().Quantity);
            Assert.AreEqual(10.50m * 3, updatedOrder.TotalPrice);
        }

        [TestMethod]
        public async Task AddProductToOrder_ExistingProduct_ShouldCombineQuantities()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Quantity = 2 }
                }
            };

            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Act - Thêm cùng product với quantity khác
            var updatedOrder = await _orderService.AddProductToOrderAsync(createdOrder.Id, 1, 3);

            // Assert - Quantity phải được cộng dồn: 2 + 3 = 5
            Assert.IsNotNull(updatedOrder);
            Assert.AreEqual(1, updatedOrder.OrderItems.Count);
            Assert.AreEqual(5, updatedOrder.OrderItems.First().Quantity);
            Assert.AreEqual(10.50m * 5, updatedOrder.TotalPrice);
        }

        [TestMethod]
        public async Task UpdateProductQuantity_ShouldUpdateSuccessfully()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Quantity = 2 }
                }
            };

            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Act
            var updatedOrder = await _orderService.UpdateProductQuantityAsync(createdOrder.Id, 1, 10);

            // Assert
            Assert.IsNotNull(updatedOrder);
            Assert.AreEqual(10, updatedOrder.OrderItems.First().Quantity);
            Assert.AreEqual(10.50m * 10, updatedOrder.TotalPrice);
        }

        [TestMethod]
        public async Task RemoveProductFromOrder_ShouldRemoveSuccessfully()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Quantity = 2 },
                    new OrderItem { ProductId = 2, Quantity = 1 }
                }
            };

            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Act
            var updatedOrder = await _orderService.RemoveProductFromOrderAsync(createdOrder.Id, 1);

            // Assert
            Assert.IsNotNull(updatedOrder);
            Assert.AreEqual(1, updatedOrder.OrderItems.Count);
            Assert.AreEqual(2, updatedOrder.OrderItems.First().ProductId);
            Assert.AreEqual(15.75m, updatedOrder.TotalPrice);
        }

        #endregion

        #region Complex Business Logic Tests

        [TestMethod]
        public async Task CreateComplexOrder_WithMultipleProducts_ShouldCalculateCorrectTotals()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "John Doe",
                CustomerEmail = "john@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Quantity = 5 },   // Product A: $10.50 * 5 = $52.50
                    new OrderItem { ProductId = 2, Quantity = 3 },   // Product B: $15.75 * 3 = $47.25
                    new OrderItem { ProductId = 3, Quantity = 2 }    // Product C: $8.25 * 2 = $16.50
                }
            };

            // Act
            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Assert
            Assert.IsNotNull(createdOrder);
            Assert.AreEqual(3, createdOrder.OrderItems.Count);
            Assert.AreEqual(10, createdOrder.TotalQuantity); // 5 + 3 + 2
            Assert.AreEqual(116.25m, createdOrder.TotalPrice); // $52.50 + $47.25 + $16.50
        }

        [TestMethod]
        public async Task OrderWorkflow_CreateAddUpdateRemove_ShouldWorkCorrectly()
        {
            // Arrange & Act 1: Create empty order
            var order = new Order
            {
                CustomerName = "Workflow Test",
                CustomerEmail = "workflow@example.com"
            };
            var createdOrder = await _orderService.CreateOrderAsync(order);
            Assert.AreEqual(0, createdOrder.OrderItems.Count);

            // Act 2: Add first product
            var order1 = await _orderService.AddProductToOrderAsync(createdOrder.Id, 1, 2);
            Assert.AreEqual(1, order1.OrderItems.Count);
            Assert.AreEqual(2, order1.OrderItems.First().Quantity);

            // Act 3: Add same product again (should combine)
            var order2 = await _orderService.AddProductToOrderAsync(createdOrder.Id, 1, 3);
            Assert.AreEqual(1, order2.OrderItems.Count);
            Assert.AreEqual(5, order2.OrderItems.First().Quantity);

            // Act 4: Add different product
            var order3 = await _orderService.AddProductToOrderAsync(createdOrder.Id, 2, 1);
            Assert.AreEqual(2, order3.OrderItems.Count);

            // Act 5: Update quantity of first product
            var order4 = await _orderService.UpdateProductQuantityAsync(createdOrder.Id, 1, 10);
            var product1Item = order4.OrderItems.First(x => x.ProductId == 1);
            Assert.AreEqual(10, product1Item.Quantity);

            // Act 6: Remove first product
            var order5 = await _orderService.RemoveProductFromOrderAsync(createdOrder.Id, 1);
            Assert.AreEqual(1, order5.OrderItems.Count);
            Assert.AreEqual(2, order5.OrderItems.First().ProductId);
        }

        #endregion

        #region Error Handling Integration Tests

        [TestMethod]
        public async Task CreateOrder_WithInvalidProduct_ShouldThrowException()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 999, Quantity = 1 } // Non-existent product
                }
            };

            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.CreateOrderAsync(order));
            
            Assert.AreEqual("Product with ID 999 not found", exception.Message);
        }

        [TestMethod]
        public async Task AddProductToOrder_WithInvalidOrder_ShouldThrowException()
        {
            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.AddProductToOrderAsync(999, 1, 1));
            
            Assert.AreEqual("Order with ID 999 not found", exception.Message);
        }

        [TestMethod]
        public async Task AddProductToOrder_WithInvalidProduct_ShouldThrowException()
        {
            // Arrange
            var order = new Order
            {
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com"
            };
            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Act & Assert
            var exception = await Assert.ThrowsExceptionAsync<InvalidOperationException>(
                () => _orderService.AddProductToOrderAsync(createdOrder.Id, 999, 1));
            
            Assert.AreEqual("Product with ID 999 not found", exception.Message);
        }

        #endregion

        #region Database Persistence Tests

        [TestMethod]
        public async Task OrderChanges_ShouldBePersisted()
        {
            // Arrange & Act 1: Create order
            var order = new Order
            {
                CustomerName = "Persistence Test",
                CustomerEmail = "persist@example.com",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Quantity = 3 }
                }
            };
            var createdOrder = await _orderService.CreateOrderAsync(order);

            // Act 2: Retrieve order using same context to verify persistence
            var retrievedOrder = await _orderService.GetOrderByIdAsync(createdOrder.Id);

            // Assert
            Assert.IsNotNull(retrievedOrder);
            Assert.AreEqual("Persistence Test", retrievedOrder.CustomerName);
            Assert.AreEqual(1, retrievedOrder.OrderItems.Count);
            Assert.AreEqual(3, retrievedOrder.OrderItems.First().Quantity);
        }

        #endregion
    }
}
