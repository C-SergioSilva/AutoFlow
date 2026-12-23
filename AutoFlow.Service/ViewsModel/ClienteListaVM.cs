using AutoFlow.Domain.Enum;

namespace AutoFlow.Service.ViewsModel
{
    // Só para SAÍDA (listagem). Repare: não existe o campo "Documento".
    public class ClienteListaVM
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string TelefoneWhatsApp { get; set; } = string.Empty;
        public TipoCliente Tipo { get; set; }
        public string DocumentoMascarado { get; set; } = string.Empty;
        public ICollection<VeiculoVM> Veiculos { get; set; } = new List<VeiculoVM>();
    }
}