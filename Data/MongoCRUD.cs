using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace ProductDb.Data
{
    public class MongoCRUD
    {
        private IMongoDatabase db;
        public MongoCRUD(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
        }

        public async Task<Product> AddProduct(string collectionToUse,Product product)
        {
            var collection = db.GetCollection<Product>(collectionToUse);
            await collection.InsertOneAsync(product);
            return product;
        }
        public async Task<List<Product>> GetAllProducts(string collectionToUse)
        {
            var collection = db.GetCollection<Product>(collectionToUse);
            var products = await collection.AsQueryable().ToListAsync();
            return products;
        }
        public async Task<Product> UpdateProduct(string collectionToUse,string id,Product updatedProduct)
        {
            var collection = db.GetCollection<Product>(collectionToUse);
            updatedProduct.Id = id;
            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedProduct);
            if(result.MatchedCount == 0)
            {
                return null;

            }
            return updatedProduct;
        }
        public async Task<string> DeleteProduct(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Product>(collectionToUse);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Product deleted";
        }
        
        public async Task<Product> GetProduct(string collectionToUse,string id)
        {
            var collection = db.GetCollection<Product>(collectionToUse);
            var product = await collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return product;
        }




    }
}
