using ShoppingWithAuth.Common;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Services.Products
{
    public interface IProductServices
    {
        Result<object> GetAll(ProductFilterDto filter);
        Result<Product> GetById(int id);
        Result<Product> Create(CreateProductDto req);
        Result<Product> Update(int id, UpdateProductDto req);
        Result<bool> Delete(int id);
    }
}
