using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ApiNetMongoDb.Models;

public class Produto
{
    
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("Nome")]
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public string Imagem { get; set; }
    public decimal Preco { get; set; }
    public string Categoria { get; set; }
}