using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using HandsOn.Core.Dtos;
using HandsOn.Core.Interfaces;
using HandsOn.WebApi.Controllers;

namespace HandsOn.Tests.Controllers
{
    [TestFixture]
    public class ProductsControllerTests
    {
        private Mock<IProductService> _mockProductService;
        private ProductsController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockProductService = new Mock<IProductService>();
            _controller = new ProductsController(_mockProductService.Object);
        }

        [Test]
        public async Task GetAll_ReturnsOkResult_WithProducts()
        {
            // Arrange
            var products = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Product A" },
                new ProductDto { Id = 2, Name = "Product B" }
            };
            _mockProductService.Setup(s => s.GetProductsAsync()).ReturnsAsync(products);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(products));
        }

        [Test]
        public async Task GetById_ReturnsOkResult_WithProduct()
        {
            // Arrange
            var product = new ProductDto { Id = 10, Name = "Laptop" };
            _mockProductService.Setup(s => s.GetProductByIdAsync(10)).ReturnsAsync(product);

            // Act
            var result = await _controller.GetById(10);

            // Assert
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(product));
        }

        [Test]
        public async Task Create_ValidDto_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new ProductCreateDto { Name = "New Desk", Price = 150m };
            var productDto = new ProductDto { Id = 5, Name = "New Desk", Price = 150m };
            _mockProductService.Setup(s => s.CreateProductAsync(createDto)).ReturnsAsync(productDto);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result as CreatedAtActionResult;
            Assert.That(createdResult, Is.Not.Null);
            Assert.That(createdResult!.StatusCode, Is.EqualTo(201));
            Assert.That(createdResult.ActionName, Is.EqualTo(nameof(ProductsController.GetById)));
            Assert.That(createdResult.RouteValues!["id"], Is.EqualTo(5));
            Assert.That(createdResult.Value, Is.EqualTo(productDto));
        }
    }
}
