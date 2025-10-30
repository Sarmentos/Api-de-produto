using Exemplo.model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var produtos = new List<Produto>
{
    new Produto { Id = 1, Nome = "Teclado Mecânico", Preco = 299.90M },
    new Produto { Id = 2, Nome = "Mouse Gamer", Preco = 149.90M }
};

app.MapGet("/produtos", () =>
{
    return produtos.Any()
        ? Results.Ok(produtos)
        : Results.NoContent();
})
.WithName("GetProdutos")
.WithOpenApi();

app.MapGet("/produtos/{id:int}", (int id) =>
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);
    return produto is not null
        ? Results.Ok(produto)
        : Results.NotFound($"Produto com ID {id} não encontrado.");
})
.WithName("GetProdutoPorId")
.WithOpenApi();

app.MapPost("/produtos", (Produto produto) =>
{
    if (produtos.Any(p => p.Id == produto.Id))
        return Results.Conflict($"Já existe um produto com o ID {produto.Id}.");

    produto.Id = produtos.Max(p => p.Id) + 1; // gera ID automático
    produtos.Add(produto);
    return Results.Created($"/produtos/{produto.Id}", produto);
})
.WithName("CreateProduto")
.WithOpenApi();

app.MapPut("/produtos/{id:int}", (int id, Produto updatedProduto) =>
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);
    if (produto is null)
        return Results.NotFound($"Produto com ID {id} não encontrado.");

    produto.Nome = updatedProduto.Nome;
    produto.Preco = updatedProduto.Preco;

    return Results.Ok(produto);
})
.WithName("UpdateProduto")
.WithOpenApi();

app.MapDelete("/produtos/{id:int}", (int id) =>
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);
    if (produto is null)
        return Results.NotFound($"Produto com ID {id} não encontrado.");

    produtos.Remove(produto);
    return Results.Ok($"Produto '{produto.Nome}' removido com sucesso.");
})
.WithName("DeleteProduto")
.WithOpenApi();

app.Run();
