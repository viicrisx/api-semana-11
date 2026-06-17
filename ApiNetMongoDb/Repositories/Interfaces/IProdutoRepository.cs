using ApiNetMongoDb.Models;

namespace ApiNetMongoDb.Repositories.Interfaces;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> BuscarProdutos();
    Task<Produto> BuscarProduto(string id);
    Task<IEnumerable<Produto>> BuscarProdutoPorNome(string nome);

    Task CriarProduto(Produto produto);
    Task<bool> AtualizarProduto(Produto produto);
    Task<bool> RemoverProdutos(string id);
    Task<IEnumerable<Produto>> BuscarProdutoPorCategoria(string categoria);
}