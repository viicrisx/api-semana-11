using ApiNetMongoDb.Data;
using ApiNetMongoDb.Models;
using ApiNetMongoDb.Repositories;
using ApiNetMongoDb.Repositories.Interfaces;
using MongoDB.Driver;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICatalogoContext, CatalogoContext>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

// Index MongoDb
//Builders<Produto>.IndexKeys.Ascending(p => p.Nome);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();