namespace HelpDesk.Api.Models;

public class Mensagem
{
    public int Id { get; set; }

    public string Conteudo { get; set; } = string.Empty;

    public DateTime DataEnvio { get; set; } = DateTime.UtcNow;

    public int ChamadoId { get; set; }

    public Chamado Chamado { get; set; } = null!;

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;
}