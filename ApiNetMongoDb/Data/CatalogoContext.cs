using ApiNetMongoDb.Models;
using MongoDB.Driver;

namespace ApiNetMongoDb.Data;

public class CatalogoContext : ICatalogoContext
{
    public CatalogoContext(IConfiguration configuration)
    {
        var client = new MongoClient(configuration.GetValue<string>
            ("DatabaseSettings:ConnectionString"));

        var database = client.GetDatabase(configuration.GetValue<string>
            ("DatabaseSettings:DatabaseName"));

        Produtos = database.GetCollection<Produto>(configuration.GetValue<string>
            ("DatabaseSettings:CollectionName"));

        // Criando índice no campo Nome
        //var indexKeysDefinition = Builders<Produto>.IndexKeys.Ascending(p => p.Nome);
        //Produtos.Indexes.CreateOne(new CreateIndexModel<Produto>(indexKeysDefinition));

        CatalogoContextSeed.SeedData(Produtos);
    }
    public IMongoCollection<Produto> Produtos {  get; }
}