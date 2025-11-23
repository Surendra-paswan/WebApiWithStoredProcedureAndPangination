using AutoMapper;
using ProductApi.DTOs;
using ProductApi.Entities;
using ProductApi.Repositories;

namespace ProductApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _env = env;
        }

        public async Task<PagedResult<ProductDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(pageNumber, pageSize);
            return new PagedResult<ProductDto>
            {
                Items = _mapper.Map<List<ProductDto>>(items),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
            => _mapper.Map<ProductDto>(await _unitOfWork.Products.GetByIdAsync(id));

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var imageUrl = await SaveImageAsync(dto.Image);
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                ImageUrl = imageUrl
            };

            product.Id = await _unitOfWork.Products.CreateAsync(product);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
        {
            var existing = await _unitOfWork.Products.GetByIdAsync(id);
            if (existing == null) return false;

            if (dto.Image != null)
            {
                DeleteImage(existing.ImageUrl);
                existing.ImageUrl = await SaveImageAsync(dto.Image);
            }

            existing.Name = dto.Name;
            existing.Price = dto.Price;
            existing.Description = dto.Description;

            await _unitOfWork.Products.UpdateAsync(existing);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var p = await _unitOfWork.Products.GetByIdAsync(id);
            if (p == null) return false;

            DeleteImage(p.ImageUrl);
            await _unitOfWork.Products.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;
            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);
            var name = Guid.NewGuid() + "_" + Path.GetFileName(file.FileName);
            var path = Path.Combine(folder, name);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return "/uploads/" + name;
        }

        private void DeleteImage(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            var path = Path.Combine(_env.WebRootPath, url.TrimStart('/'));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}