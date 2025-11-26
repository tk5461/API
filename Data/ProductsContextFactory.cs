using lessoon1.Data;
using System;
using Microsoft.EntityFrameworkCore;

public class ProductsContextFactory
{

    private const string ConnectionString = "Server=Srv2\\pupils;DataBase=HadasMiniLove2;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;";

    public static ProductsContext CreateContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ProductsContext>();
        optionsBuilder.UseSqlServer(ConnectionString);
        return new ProductsContext(optionsBuilder.Options);
    }
}


