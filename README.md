# API .NET + MongoDB

## 📌 Sobre o Projeto

Este projeto é uma API REST desenvolvida com ASP.NET Core 8 utilizando MongoDB como banco de dados.

A aplicação implementa um catálogo de produtos com operações CRUD:

* Criar produtos
* Listar produtos
* Buscar produto por ID
* Buscar produto por nome
* Atualizar produto
* Remover produto

O projeto utiliza:

* ASP.NET Core Web API
* MongoDB
* Repository Pattern
* Dependency Injection
* Swagger/OpenAPI

---

# 📂 Estrutura do Projeto

```txt
ApiNetMongoDb/
│
├── Controllers/
│   └── CatalogoController.cs
│
├── Data/
│   ├── CatalogoContext.cs
│   ├── CatalogoContextSeed.cs
│   └── ICatalogoContext.cs
│
├── Models/
│   └── Produto.cs
│
├── Repositories/
│   ├── Interfaces/
│   │   └── IProdutoRepository.cs
│   └── ProdutoRepository.cs
│
├── Properties/
│   └── launchSettings.json
│
├── appsettings.json
├── Program.cs
└── ApiNetMongoDb.csproj
```

---

# 🚀 Fluxo da Aplicação

O fluxo principal da aplicação funciona assim:

```txt
Controller
   ↓
Repository
   ↓
Context
   ↓
MongoDB
```

## Explicação

### 1. Controller

Recebe as requisições HTTP.

Exemplo:

* GET
* POST
* PUT
* DELETE

### 2. Repository

Contém a lógica de acesso aos dados.

### 3. Context

Realiza a conexão com o MongoDB.

### 4. MongoDB

Banco NoSQL onde os produtos são armazenados.

---

# 📦 Arquivo: ApiNetMongoDb.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
```

Define que o projeto é uma aplicação web ASP.NET.

---

## Framework utilizado

```xml
<TargetFramework>net8.0</TargetFramework>
```

O projeto utiliza o .NET 8.

---

## Nullable

```xml
<Nullable>enable</Nullable>
```

Ativa verificação de valores nulos.

---

## Pacotes instalados

```xml
<PackageReference Include="MongoDB.Driver" Version="3.8.1" />
```

Driver oficial do MongoDB.

### Responsável por:

* Conectar no banco
* Criar consultas
* Inserir documentos
* Atualizar documentos
* Remover documentos

---

```xml
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
```

Biblioteca responsável pelo Swagger.

Permite gerar documentação automática da API.

---

# ⚙️ Arquivo: Program.cs

O `Program.cs` é o coração da aplicação.

Ele:

* Configura os serviços
* Configura middleware
* Inicializa a API

---

## Importações

```csharp
using ApiNetMongoDb.Data;
using ApiNetMongoDb.Models;
using ApiNetMongoDb.Repositories;
using ApiNetMongoDb.Repositories.Interfaces;
using MongoDB.Driver;
```

Esses namespaces permitem utilizar:

* Context
* Repository
* Modelos
* MongoDB

---

## Criando o Builder

```csharp
var builder = WebApplication.CreateBuilder(args);
```

Cria a aplicação ASP.NET.

---

## Registrando Controllers

```csharp
builder.Services.AddControllers();
```

Habilita o uso de Controllers.

---

## Swagger

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

Ativa:

* documentação automática
* interface gráfica do Swagger

---

## Dependency Injection

```csharp
builder.Services.AddScoped<ICatalogoContext, CatalogoContext>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
```

Aqui acontece a Injeção de Dependência.

## O que isso significa?

Sempre que a aplicação precisar de:

```csharp
IProdutoRepository
```

Ela automaticamente entregará:

```csharp
ProdutoRepository
```

Isso reduz acoplamento.

---

## Build da aplicação

```csharp
var app = builder.Build();
```

Compila a aplicação.

---

## Ambiente de desenvolvimento

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Ativa o Swagger apenas em ambiente de desenvolvimento.

---

## Middleware

```csharp
app.UseCors("AllowAll");
app.UseAuthorization();
```

### UseCors

Permite requisições externas.

### UseAuthorization

Ativa autorização.

---

## MapControllers

```csharp
app.MapControllers();
```

Mapeia os endpoints dos controllers.

---

## Executando API

```csharp
app.Run();
```

Inicia o servidor.

---

# 🧠 Model: Produto.cs

Representa a estrutura do documento salvo no MongoDB.

---

## Classe Produto

```csharp
public class Produto
```

Modelo principal da aplicação.

---

## Id

```csharp
[BsonId]
[BsonRepresentation(BsonType.ObjectId)]
public string Id { get; set; }
```

### Explicação

* `[BsonId]` → define chave primária
* `ObjectId` → tipo padrão do MongoDB

---

## Nome

```csharp
[BsonElement("Nome")]
public string Nome { get; set; }
```

Mapeia o campo `Nome` no MongoDB.

---

## Outras propriedades

```csharp
public string Descricao { get; set; }
public string Imagem { get; set; }
public decimal Preco { get; set; }
public string Categoria { get; set; }
```

Representam os dados do produto.

---

# 🗄️ Data Layer

A pasta `Data` contém a configuração do banco.

---

# 📄 ICatalogoContext.cs

```csharp
public interface ICatalogoContext
```

Define um contrato.

---

## Coleção Produtos

```csharp
IMongoCollection<Produto> Produtos { get; }
```

Representa a coleção do MongoDB.

Equivalente a uma tabela no SQL.

---

# 📄 CatalogoContext.cs

Responsável por:

* Conectar no MongoDB
* Selecionar banco
* Selecionar coleção

---

## MongoClient

```csharp
var client = new MongoClient(configuration.GetValue<string>
("DatabaseSettings:ConnectionString"));
```

Cria conexão com o MongoDB.

---

## Database

```csharp
var database = client.GetDatabase(configuration.GetValue<string>
("DatabaseSettings:DatabaseName"));
```

Seleciona o banco de dados.

---

## Collection

```csharp
Produtos = database.GetCollection<Produto>(configuration.GetValue<string>
("DatabaseSettings:CollectionName"));
```

Seleciona a coleção `Produtos`.

---

## Seed

```csharp
CatalogoContextSeed.SeedData(Produtos);
```

Insere dados iniciais no banco.

---

# 🌱 CatalogoContextSeed.cs

Classe responsável por popular o banco.

---

## Verificando se existem produtos

```csharp
bool existeProduto = produtoCollection.Find(p => true).Any();
```

Verifica se já existe algum documento.

---

## Inserindo produtos

```csharp
produtoCollection.InsertManyAsync(GetProdutos());
```

Insere produtos padrões.

---

## Produtos Mockados

A função `GetProdutos()` retorna uma lista fixa de produtos.

Exemplos:

* iPhone X
* Samsung Galaxy S21
* MacBook Pro
* iPad Pro

---

# 🧱 Repository Pattern

O projeto utiliza Repository Pattern.

## Objetivo

Separar:

* regras de negócio
* acesso ao banco

---

# 📄 IProdutoRepository.cs

Interface que define os métodos do repositório.

---

## Métodos

```csharp
Task<IEnumerable<Produto>> BuscarProdutos();
```

Lista todos os produtos.

---

```csharp
Task<Produto> BuscarProduto(string id);
```

Busca um produto por ID.

---

```csharp
Task<IEnumerable<Produto>> BuscarProdutoPorNome(string nome);
```

Busca produtos por nome.

---

```csharp
Task CriarProduto(Produto produto);
```

Cria produto.

---

```csharp
Task<bool> AtualizarProduto(Produto produto);
```

Atualiza produto.

---

```csharp
Task<bool> RemoverProdutos(string id);
```

Remove produto.

---

# 📄 ProdutoRepository.cs

Implementa a interface `IProdutoRepository`.

Aqui fica toda a lógica de acesso ao MongoDB.

---

## Construtor

```csharp
private readonly ICatalogoContext _context;
```

Recebe o contexto do MongoDB.

---

# 🔎 Buscar Produtos

```csharp
return await _context.Produtos.Find(p => true).ToListAsync();
```

### Explicação

* `Find(p => true)` → pega todos os documentos
* `ToListAsync()` → converte em lista

---

# 🔎 Buscar Produto por ID

```csharp
return await _context.Produtos.Find(p => p.Id == id).FirstOrDefaultAsync();
```

Busca o primeiro produto com ID correspondente.

---

# 🔎 Buscar Produto por Nome

```csharp
FilterDefinition<Produto> filtro = Builders<Produto>.Filter.Regex(
    p => p.Nome,
    new BsonRegularExpression(nome, "i")
);
```

### Explicação

Utiliza Regex no MongoDB.

O `"i"` significa:

```txt
case insensitive
```

Ou seja:

* iphone
* Iphone
* IPHONE

Todos funcionam.

---

# ➕ Criar Produto

```csharp
await _context.Produtos.InsertOneAsync(produto);
```

Insere um novo documento.

---

# ✏️ Atualizar Produto

```csharp
await _context.Produtos.ReplaceOneAsync(
    filter: g => g.Id == produto.Id,
    replacement: produto
);
```

Substitui o documento inteiro.

---

# ❌ Remover Produto

```csharp
DeleteResult removerResultado = await _context.Produtos.DeleteOneAsync(filtro);
```

Remove um documento.

---

# 🌐 Controller

# 📄 CatalogoController.cs

O Controller recebe requisições HTTP.

---

## Route

```csharp
[Route("api/[controller]")]
```

Define a rota:

```txt
/api/catalogo
```

---

## ApiController

```csharp
[ApiController]
```

Ativa:

* validação automática
* binding automático
* respostas HTTP automáticas

---

## Dependency Injection

```csharp
private readonly IProdutoRepository _repository;
```

Recebe o repositório.

---

# 📥 Endpoint GET

```csharp
[HttpGet]
```

Busca todos os produtos.

---

# 📥 GET por ID

```csharp
[HttpGet("{id:length(24)}", Name = "BuscarProduto")]
```

### Explicação

O MongoDB ObjectId possui 24 caracteres.

---

# 📥 GET por Nome

```csharp
[HttpGet("{nome}")]
```

Busca produto pelo nome.

---

# 📤 POST

```csharp
[HttpPost]
```

Cria um produto.

---

## CreatedAtRoute

```csharp
return CreatedAtRoute("BuscarProduto", new { id = produto.Id }, produto);
```

Retorna:

* status 201
* localização do recurso criado

---

# ✏️ PUT

```csharp
[HttpPut]
```

Atualiza um produto.

---

# ❌ DELETE

```csharp
[HttpDelete("{id:length(24)}")]
```

Remove um produto.

---

# ⚙️ appsettings.json

Arquivo de configuração da aplicação.

---

## DatabaseSettings

```json
"DatabaseSettings": {
  "ConnectionString": "...",
  "DatabaseName": "CatalogoDb",
  "CollectionName": "Produtos"
}
```

### ConnectionString

String de conexão do MongoDB.

### DatabaseName

Nome do banco.

### CollectionName

Nome da coleção.

---

# 📘 Swagger

Após executar a API:

```bash
dotnet run
```

Acesse:

```txt
https://localhost:xxxx/swagger
```

O Swagger permite:

* testar endpoints
* visualizar contratos
* enviar requisições

---

# ▶️ Como Executar o Projeto

## 1. Restaurar pacotes

```bash
dotnet restore
```

---

## 2. Executar projeto

```bash
dotnet run
```

---

## 3. Abrir Swagger

```txt
https://localhost:xxxx/swagger
```

---

# 📌 Endpoints da API

## Buscar todos

```http
GET /api/catalogo
```

---

## Buscar por ID

```http
GET /api/catalogo/{id}
```

---

## Buscar por nome

```http
GET /api/catalogo/{nome}
```

---

## Criar produto

```http
POST /api/catalogo
```

Exemplo:

```json
{
  "nome": "Notebook Gamer",
  "descricao": "RTX 4060",
  "imagem": "notebook.png",
  "preco": 8500,
  "categoria": "Notebook"
}
```

---

## Atualizar produto

```http
PUT /api/catalogo
```

---

## Remover produto

```http
DELETE /api/catalogo/{id}
```

---

# 🏗️ Padrões Utilizados

## Repository Pattern

Responsável por:

* separar acesso ao banco
* facilitar manutenção
* facilitar testes

---

## Dependency Injection

Responsável por:

* desacoplar classes
* facilitar troca de implementações
* melhorar manutenção

---

# 📚 Tecnologias Utilizadas

* ASP.NET Core 8
* MongoDB
* MongoDB Driver
* Swagger
* C#
* REST API

---

# ✅ Melhorias Futuras

Sugestões para evoluir o projeto:

* Adicionar autenticação JWT
* Adicionar validações com FluentValidation
* Implementar paginação
* Adicionar Docker
* Criar testes unitários
* Implementar logs
* Criar camada de serviços
* Adicionar cache

---

# 👨‍💻 Conclusão

Este projeto demonstra:

* criação de API REST
* integração com MongoDB
* uso de Repository Pattern
* injeção de dependência
* uso de Swagger
* arquitetura em camadas

É um ótimo projeto base para estudos de ASP.NET Core com MongoDB.
