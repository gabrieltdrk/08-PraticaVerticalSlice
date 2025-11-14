using AprendizadoVerticalSlice.Infraestrutura;

namespace AprendizadoVerticalSlice.Funcionalidades.Categorias.ObterCategoriaPorId;

/// <summary>
/// Record de resposta ao obter uma categoria por ID.
/// </summary>
public record CategoriaResposta(
    int Id,
    string Nome,
    string? Descricao
);

/// <summary>
/// Handler responsável por obter uma categoria específica pelo seu ID.
/// </summary>
public class ObterCategoriaPorIdHandler
{
    private readonly BancoDeDados _bancoDeDados;

    public ObterCategoriaPorIdHandler(BancoDeDados bancoDeDados)
    {
        _bancoDeDados = bancoDeDados;
    }

    /// <summary>
    /// Executa a busca da categoria por ID.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <returns>CategoriaResposta? — nulo caso não exista.</returns>
    public async Task<CategoriaResposta?> Executar(int id)
    {
        var categoria = await _bancoDeDados.Categorias.FindAsync(id);

        if (categoria is null)
            return null;

        return new CategoriaResposta(
            categoria.Id,
            categoria.Nome,
            categoria.Descricao
        );
    }
}
