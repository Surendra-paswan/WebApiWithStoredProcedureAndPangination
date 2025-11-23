using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Entities;
using System.Data;

namespace ProductApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;

        public async Task<int> CreateAsync(Product product)
        {
            var pName = new SqlParameter("@Name", product.Name);
            var pPrice = new SqlParameter("@Price", product.Price);
            var pDesc = new SqlParameter("@Description", product.Description ?? (object)DBNull.Value);
            var pImg = new SqlParameter("@ImageUrl", product.ImageUrl ?? (object)DBNull.Value);
            var pId = new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_CreateProduct @Name, @Price, @Description, @ImageUrl, @NewId OUTPUT",
                pName, pPrice, pDesc, pImg, pId);

            return (int)pId.Value;
        }

        public async Task UpdateAsync(Product product)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateProduct @Id, @Name, @Price, @Description, @ImageUrl",
                new SqlParameter("@Id", product.Id),
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@Description", product.Description ?? (object)DBNull.Value),
                new SqlParameter("@ImageUrl", product.ImageUrl ?? (object)DBNull.Value));
        }

        public async Task DeleteAsync(int id)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteProduct @Id", new SqlParameter("@Id", id));
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var p = new SqlParameter("@Id", id);
            var list = await _context.Set<Product>()
                .FromSqlRaw("EXEC sp_GetProductById @Id", p)
                .ToListAsync();
            return list.FirstOrDefault();
        }

        public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var pageParam = new SqlParameter("@PageNumber", pageNumber);
            var sizeParam = new SqlParameter("@PageSize", pageSize);

            var items = await _context.Set<Product>()
                .FromSqlRaw("EXEC sp_GetProductsPaged @PageNumber, @PageSize", pageParam, sizeParam)
                .ToListAsync();

            var totalCount = await _context.Set<Product>().CountAsync();

            return (items, totalCount);
        }
    }
}