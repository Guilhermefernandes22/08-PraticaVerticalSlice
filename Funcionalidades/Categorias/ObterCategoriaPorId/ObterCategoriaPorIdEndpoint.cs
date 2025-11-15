using Microsoft.AspNetCore.Http.HttpResults;

namespace AprendizadoVerticalSlice.Funcionalidades.Categorias.ObterCategoriaPorId
{
    public static class ObterCategoriaPorIdEndpoint
    {
        public static void MapObterCategoriaPorId(this IEndpointRouteBuilder rotas)
        {
            rotas.MapGet("/api/categorias/{id:int}", async (
                int id,
                ObterCategoriaPorIdHandler handler) =>
            {
                var resultado = await handler.Executar(id);

                if (resultado is null)
                    return Results.NotFound();

                return Results.Ok(resultado);

            })
            .WithName("ObterCategoriaPorId")
            .WithTags("Categorias")
            .Produces<CategoriaResposta>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
        }
    }
}
