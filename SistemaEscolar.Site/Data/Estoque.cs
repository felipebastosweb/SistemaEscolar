namespace SistemaEscolar.Site.Data;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public enum TipoMovimentacaoEstoque {
    /* 
     Entrada: Recebimento de compra de fornecedor (nota fiscal de compra), devolução de venda pelo cliente,
     retorno de transferência entre filiais ou produção própria
    Adicionar mercadorias disponíveis para venda ou produção. 
     */
    Entrada,
    /*
     Garrafas quebradas, caixas amassadas, produtos com embalagem rasgada, itens vencidos (perecíveis)
     Retirar o item vendável do sistema e transferi-lo para um local de descarte ou ajuste de inventário
     */
    Avaria,
    /*
     Furo de estoque (saldo no sistema diferente do físico), mercadoria não localizada
     Baixar a mercadoria para ajustar o saldo contábil ao saldo físico real, assumindo o prejuízo
     */
    Extravio,
    /*
     Baixa de material para consumo próprio da empresa ou baixa por perecimento
    Regularizar o saldo do estoque no ERP após a detecção de inconsistências (quebra/extravio/perda)
     */
    Baixa,
    /*
     Movimenta o produto de um depósito A para um depósito B sem alterar o saldo total da empresa
     */
    Transferencia,
    /*
     Saída de mercadoria para um parceiro, mas que ainda pertence à empresa, não sendo uma venda final. 
     */
    Consignado,
    /*
     Saída da mercadoria para fins sociais, não será vendido
     */
    Doacao,
    /*
     Saída: Venda de produtos (nota fiscal de saída), transferência para outra unidade,
    remessa para conserto ou uso/consumo interno
    Registrar o fluxo de materiais para o destino final (cliente ou outro departamento)
     */
    Saida
}

public class MovimentacaoDeEstoque : AuditedModel
{
    public TipoMovimentacaoEstoque Tipo { get; set; }
    public int CompraItemId { get; set; }
    [ForeignKey("CompraItemId")]
    public CompraItem CompraItem { get; set; } = null!;
    public int Quantidade { get; set; } = 0;
    public string Motivo { get; set; } = string.Empty;
    public int? VendaItemId { get; set; }
    [ForeignKey("VendaItemId")]
    public VendaItem? VendaItem { get; set; }
}



