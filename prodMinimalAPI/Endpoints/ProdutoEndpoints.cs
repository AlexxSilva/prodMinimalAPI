using prodMinimalAPI.Services;

namespace prodMinimalAPI.Endpoints
{
    public  static class ProdutoEndpoints
    {
        public static void MapProdutoEndpoints(this WebApplication app)
            {
                app.MapGet("/produtos", (ProdutoService produtoService) =>
                {
                    var produtos = produtoService.ObterTodos();
                    return Results.Ok(produtos);
                });
    
                app.MapGet("/produtos/{id}", (int id, ProdutoService produtoService) =>
                {
                    var produto = produtoService.ObterPorId(id);
                    if (produto is null)
                    {
                        return Results.NotFound();
                    }
                    return Results.Ok(produto);
                });
        }
    }
}
