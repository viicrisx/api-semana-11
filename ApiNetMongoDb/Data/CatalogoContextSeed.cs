using ApiNetMongoDb.Models;
using MongoDB.Driver;

namespace ApiNetMongoDb.Data;

public class CatalogoContextSeed
{
    public static void SeedData(IMongoCollection<Produto> produtoCollection)
    {
        bool existeProduto = produtoCollection.Find(p => true).Any();
        if (!existeProduto)
        {
            produtoCollection.InsertManyAsync(GetProdutos());
        }
    }

    private static IEnumerable<Produto> GetProdutos()
    {
        return new List<Produto>()
        {
            new Produto()
            {
                Id = "602d2149e773f2a3990b47f5",
                Nome = "IPhone X",
                Descricao = "Este iPhone X é bom",
                Imagem = "produto1.png",
                Preco = 950.00m,
                Categoria = "Smart Phone"
            },
            new Produto()
            {
                Id = "602d2149e773f2a3990b47f6",
                Nome = "Samsung Galaxy S21",
                Descricao = "Smartphone Android top de linha",
                Imagem = "produto2.png",
                Preco = 850.00m,
                Categoria = "Smart Phone"
            },
            new Produto()
            {
                Id = "602d2149e773f2a3990b47f7",
                Nome = "MacBook Pro",
                Descricao = "Notebook Apple com chip M1",
                Imagem = "produto3.png",
                Preco = 12000.00m,
                Categoria = "Notebook"
            },
            new Produto()
            {
                Id = "602d2149e773f2a3990b47f8",
                Nome = "iPad Pro",
                Descricao = "Tablet Apple de alta performance",
                Imagem = "produto4.png",
                Preco = 7000.00m,
                Categoria = "Tablet"
            },
            new Produto()
            {
                Id = "602d2149e773f2a3990b47f9",
                Nome = "AirPods Pro",
                Descricao = "Fone de ouvido sem fio com cancelamento de ruído",
                Imagem = "produto5.png",
                Preco = 1800.00m,
                Categoria = "Acessório"
            },
            new Produto()
            {
                Id = "602d2149e773f2a3990b47fa",
                Nome = "Dell XPS 15",
                Descricao = "Notebook Dell com tela 4K",
                Imagem = "produto6.png",
                Preco = 9500.00m,
                Categoria = "Notebook"
            },
        };
     }
}