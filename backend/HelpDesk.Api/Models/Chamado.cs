using HelpDesk.Api.Enums;

namespace HelpDesk.Api.Models;

public class Chamado
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public StatusChamado Status { get; set; } = StatusChamado.Aberto;

    public Prioridade Prioridade { get; set; } = Prioridade.Media;

    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

    public DateTime? DataAtualizacao { get; set; }

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public int? TecnicoId { get; set; }

    public Usuario? Tecnico { get; set; }

    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;
}