
using ProductDb.Data;

namespace ProductDb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            MongoCRUD db = new MongoCRUD("ProductCatalog");
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapPost("/product", async (Product product) =>
            {
                var record = await db.AddProduct("Products", product);
                return Results.Ok(record);
            });
            app.MapGet("/product", async () =>
            {
                var product = await db.GetAllProducts("Products");
                
                return Results.Ok(product);
                   
            });
            app.MapGet("/product/{id}", async (string id) =>
            {
                var product = await db.GetProduct("Product", id);
                if(product == null)
                {
                    return Results.NotFound();

                }
                return Results.Ok(product);


            });
            app.MapPut("/product/{id}", async (string id , Product updatedProduct) =>
            {
                var existingProduct = await db.GetProduct("Products", id);
                if(existingProduct == null)
                {
                    return Results.NotFound();

                }
                updatedProduct.Id = existingProduct.Id;
                var result = await db.UpdateProduct("Products",id,updatedProduct);
                return Results.Ok(result);
            });
            app.MapDelete("/product/{id}", async (string id) =>
            {
                var course = await db.DeleteProduct("Products", id);
                return Results.Ok(course);

            });

            app.Run();
        }
    }
}
