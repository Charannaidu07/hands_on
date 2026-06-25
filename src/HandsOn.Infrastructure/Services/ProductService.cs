using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HandsOn.Core.Dtos;
using HandsOn.Core.Entities;
using HandsOn.Core.Exceptions;
using HandsOn.Core.Interfaces;

namespace HandsOn.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<IEnumerable<ProductDto>> GetProductsAsync()
        {
            var products = await _unitOfWork.Products.GetProductsWithCategoriesAsync();
            return products.Select(p => MapToDto(p));
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            // Force load category since SQLite FindAsync might not include it
            var category = await _unitOfWork.Categories.GetByIdAsync(product.CategoryId);
            product.Category = category;

            return MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(ProductCreateDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                throw new BadRequestException($"Category with ID {dto.CategoryId} does not exist.");
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            product.Category = category;
            return MapToDto(product);
        }

        public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                throw new BadRequestException($"Category with ID {dto.CategoryId} does not exist.");
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                CategoryName = product.Category != null ? product.Category.Name : "Unknown",
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
