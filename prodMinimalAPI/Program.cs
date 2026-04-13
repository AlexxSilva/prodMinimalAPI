using prodMinimalAPI.Repository;
using prodMinimalAPI.Services;
using prodMinimalAPI.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProdutoService>();
builder.Services.AddSingleton<ProdutoRepository>();

//swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//Swagger in development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.MapProdutoEndpoints();


app.Run();

