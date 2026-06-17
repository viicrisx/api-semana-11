using ApiNetMongoDb.Data;
using ApiNetMongoDb.Models;
using ApiNetMongoDb.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace ApiNetMongoDb.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly ICatalogoContext _context;
    public ProdutoRepository(ICatalogoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Produto>> BuscarProdutos()
    {
        return await _context.Produtos.Find(p => true).ToListAsync();
    }
    public async Task<Produto> BuscarProduto(string id)
    {
        return await _context.Produtos.Find(p => p.Id == id).FirstOrDefaultAsync();
    }
    public async Task<IEnumerable<Produto>> BuscarProdutoPorNome(string nome)
    {
        FilterDefinition<Produto> filtro = Builders<Produto>.Filter.Regex(p => p.Nome, new BsonRegularExpression(nome, "i"));

        return await _context.Produtos.Find(filtro).ToListAsync();
    }
    public async Task CriarProduto(Produto produto)
    {
        await _context.Produtos.InsertOneAsync(produto);
    }
    public async Task<bool> AtualizarProduto(Produto produto)
    {
        var produtoAtualizado = await _context.Produtos.ReplaceOneAsync(
            filter: g => g.Id == produto.Id, replacement: produto);

        return produtoAtualizado.IsAcknowledged && produtoAtualizado.ModifiedCount > 0;
    }
    public async Task<bool> RemoverProdutos(string id)
    {
        FilterDefinition<Produto> filtro = Builders<Produto>.Filter.Eq(p => p.Id, id);

        DeleteResult removerResultado = await _context.Produtos.DeleteOneAsync(filtro);

        return removerResultado.IsAcknowledged && removerResultado.DeletedCount > 0;
    }

    public async Task<IEnumerable<Produto>> BuscarProdutoPorCategoria(string categoria)
    {
        FilterDefinition<Produto> filtro = Builders<Produto>.Filter.Regex(p => p.Categoria, new BsonRegularExpression(categoria, "i"));

        return await _context.Produtos.Find(filtro).ToListAsync();
    }

}