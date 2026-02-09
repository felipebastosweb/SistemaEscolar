namespace SistemaEscolar.Shared.Data;



public class Genero
{
    public string Nome { get; set; } = string.Empty;
    public int LinguagemId { get; set; }
    public virtual ICollection<PessoaFisica> PessoasFisicas { get; set; } = [ ];
}


public abstract class PessoaFisica
{
    public string Nome { get; set; } = string.Empty;
    public string NomeSocial { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public int GeneroId { get; set; }
    public int? EnderecoId { get; set; }
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
}


public class TipoFiliacao
{
    public string Nome { get; set; } = string.Empty;
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
}

public class Filiacao
{
    public int PessoaFisicaId { get; set; }
    public int TipoFiliacaoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}

public class DocIdentidade
{
    public string Cpf { get; set; } = string.Empty;
    public string? Rg { get; set; }
    public string? RgUf { get; set; }
    public string? RgDataEmissao { get; set; }
    public string Naturalidade { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = string.Empty;
}


public class DocTituloDeEleitor
{
    public string? TituloDeEleitor { get; set; }
    public string? Zona { get; set; }
    public string? Secao { get; set; }
}


public abstract class PessoaJuridica
{
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public DateTime? DataDeAbertura { get; set; }
    public DateTime? DataDeEncerramento { get; set; }
}

