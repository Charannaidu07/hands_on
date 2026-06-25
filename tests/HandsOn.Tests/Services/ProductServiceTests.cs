using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using HandsOn.Core.Dtos;
using HandsOn.Core.Entities;
using HandsOn.Core.Exceptions;
using HandsOn.Core.Interfaces;
using HandsOn.Infrastructure.Services;

namespace HandsOn.Tests.Services
{
    [TestFixture]
    public class ProductServiceTests
    {
        private Mock<IUnitOfWork> _mockUow;
        private Mock<IProductRepository> _mockProductRepo;
        private Mock<IRepository<Category>> _mockCategoryRepo;
        private ProductService _productService;

        [SetUp]
        public void SetUp()
        {
            _mockUow = new Mock<IUnitOfWork>();
            _mockProductRepo = new Mock<IProductRepository>();
            _mockCategoryRepo = new Mock<IRepository<Category>>();

            // Setup unit of work properties to return mocks
            _mockUow.Setup(u => u.Products).Returns(_mockProductRepo.Object);
            _mockUow.Setup(u => u.Categories).Returns(_mockCategoryRepo.Object);

            _productService = new ProductService(_mockUow.Object);
        }

        [Test]
        public async Task GetProductByIdAsync_ProductExists_ReturnsProductDto()
        {
            // Arrange
            var existingProduct = new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 10m,
                CategoryId = 1
            };
            var existingCategory = new Category { Id = 1, Name = "Electronics" };

            _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingProduct);
            _mockCategoryRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingCategory);

            // Act
            var result = await _productService.GetProductByIdAsync(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Name, Is.EqualTo("Test Product"));
            Assert.That(result.CategoryName, Is.EqualTo("Electronics"));
            _mockProductRepo.Verify(r => r.GetByIdAsync(1), Times.Once);
        }

        [Test]
        public void GetProductByIdAsync_ProductDoesNotExist_ThrowsNotFoundException()
        {
            // Arrange
            _mockProductRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            // Act & Assert
            Assert.ThrowsAsync<NotFoundException>(async () =>
                await _productService.GetProductByIdAsync(99));

            _mockProductRepo.Verify(r => r.GetByIdAsync(99), Times.Once);
        }

        [Test]
        public async Task CreateProductAsync_ValidCategory_SavesProductAndReturnsDto()
        {
            // Arrange
            var createDto = new ProductCreateDto
            {
                Name = "New Phone",
                Price = 500m,
                CategoryId = 1
            };
            var category = new Category { Id = 1, Name = "Mobile" };

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
            _mockProductRepo.Setup(r => r.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await _productService.CreateProductAsync(createDto);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("New Phone"));
            Assert.That(result.CategoryName, Is.EqualTo("Mobile"));
            
            // Verify DB interactions
            _mockProductRepo.Verify(r => r.AddAsync(It.Is<Product>(p => p.Name == "New Phone")), Times.Once);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public void CreateProductAsync_InvalidCategory_ThrowsBadRequestException()
        {
            // Arrange
            var createDto = new ProductCreateDto
            {
                Name = "Orphan Product",
                CategoryId = 999
            };
            _mockCategoryRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

            // Act & Assert
            Assert.ThrowsAsync<BadRequestException>(async () =>
                await _productService.CreateProductAsync(createDto));

            // Verify no db changes were committed
            _mockProductRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}
