namespace SistemaEscolar.Shared.Data;

public class FornecedorCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
}


public class FornecedorMostrar
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
}

