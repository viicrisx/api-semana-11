using ApiNetMongoDb.Models;
using MongoDB.Driver;

namespace ApiNetMongoDb.Data;

public interface ICatalogoContext
{
    IMongoCollection<Produto> Produtos { get; }
}