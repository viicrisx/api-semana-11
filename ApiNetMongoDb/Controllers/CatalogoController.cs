using ApiNetMongoDb.Models;
using ApiNetMongoDb.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiNetMongoDb.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CatalogoController : ControllerBase
{
	private readonly IProdutoRepository _repository;
	
	public CatalogoController(IProdutoRepository repository)
	{
		_repository = repository;
	}

	[HttpGet]
	public async Task<ActionResult<IEnumerable<Produto>>> BuscarProdutos()
    {
        var produtos = await _repository.BuscarProdutos();

        if(produtos is null)
        {
            return NotFound();
        }

        return Ok(produtos);
	}

    [HttpGet("{id:length(24)}", Name = "BuscarProduto")]
    public async Task<ActionResult<IEnumerable<Produto>>> BuscarProdutoPorId(string id)
    {
        var produto = await _repository.BuscarProduto(id);

        if (produto is null)
        {
            return NotFound();
        }

        return Ok(produto);
    }

    [HttpGet("{nome}")]
    public async Task<ActionResult<IEnumerable<Produto>>> BuscarProdutoPorNome(string nome)
    {
        var produtos = await _repository.BuscarProdutoPorNome(nome);

        if (produtos is null)
        {
            return NotFound();
        }

        return Ok(produtos);
    }

    [HttpPost]
    public async Task<ActionResult> CriarProduto(Produto produto)
    {
        if(produto is null)
        {
            return BadRequest("Produto Invalido");
        }

        await _repository.CriarProduto(produto);

        return CreatedAtRoute("BuscarProduto", new { id = produto.Id }, produto);
    }

    [HttpPut]
    public async Task<ActionResult> AtualizarProduto(Produto produto)
    {
        if (produto is null)
        {
            return BadRequest("Produto Invalido");
        }

        await _repository.AtualizarProduto(produto);

        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<ActionResult> RemoverProduto(string id)
    {
        return Ok(await _repository.RemoverProdutos(id));
    }

    //Teste vitoria
    [HttpGet("categoria/{categoria}")]
    public async Task<ActionResult<IEnumerable<Produto>>> BuscarProdutoPorCategoria(string categoria)
    {
        var produtos = await _repository.BuscarProdutoPorCategoria(categoria);

        if (produtos is null || !produtos.Any())
        {
            return NotFound();
        }

        return Ok(produtos);
    }
}