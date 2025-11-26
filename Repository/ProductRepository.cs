using lessoon1.Data;
using lessoon1.Dto;
using lessoon1.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System;

public class ProductRepository
{

    ProductsContext context = ProductsContextFactory.CreateContext();

    //public dynamic GetProdWithCategories()
    //{

    //    var ProdTags = context.categories
    //            .Include(x => x.products)
    //            .Select(a => new
    //            {
    //                a.title,
    //                Category = a.products.Select(c => c.prodName)
    //            }).ToList();

    //    return ProdTags;
    //} 

    public dynamic GetProd()
    {

        var ProdTags = context.products
            .OrderBy(x => x.prodName).ToList();

        return ProdTags;
    }
    public List<ProductDto> GetProdDto()
    {
        return context.products.Select(p => new ProductDto
        {
            Id = p.Id,
            prodName = p.prodName,
        }).ToList();
    }


    public void AddProducts(List<Product> products)
    {
        context.products.AddRange(products);
        context.SaveChanges();
    }    
    public dynamic CreatNewUser(users users)
    {
        context.users.AddRange(users);
        context.SaveChanges();
        return context;
    }
    public bool AddProductsDto(CraeteProducteDto productDto)
    {
        Product product1 = new Product
        {
            Id = productDto.Id,
            prodName = productDto.prodName,
            cost = productDto.cost,
            //category = productDto.Idcategory,
        };

        if (context.products.Where(x => x.Id == productDto.Id).Count() == 0)
        {
            context.products.Add(product1);
            //context.SaveChanges();
            return true;
        }
        return false;
    }

    public dynamic GetProdWithCategory()
    {
        return context.products
        .Select(c => new ProuducteWithCategory
        {
            Id = c.Id,
            prodName = c.prodName,
            title = c.category.title
        })
        .ToList();
    }
    public dynamic GetCategories()
    {
        return context.categories.ToList();
    }
    public dynamic GetUsers()
    {
        return context.users.ToList();
    }
    public int CreateProdWithPrice(CraeteProducteDto product)
    {
        var outputParam = new SqlParameter
        {
            ParameterName = "@NewProdId",
            SqlDbType = System.Data.SqlDbType.Int,
            Direction = System.Data.ParameterDirection.Output
        };

        var parameters = new[]
        {
                new SqlParameter("@prodName", product.prodName),
                new SqlParameter("@cost", product.cost),
                new SqlParameter("@prodDescription", product.prodDescription),
                outputParam
        };

        context.Database.ExecuteSqlRaw(
        "EXEC spAddProd @prodName, @cost,@prodDescription, @NewProdId OUTPUT",
        parameters);

        // Get the output value
        int newProductId = (int)outputParam.Value;

        return newProductId;
    }
    public dynamic DeleteProducte(int Id)
    {
        var item = context.products.Where(y=>y.Id == Id).ToList();
        context.products.Remove(item.First());       
        context.SaveChanges();
        return item;
    }

}

