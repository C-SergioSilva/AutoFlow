using AutoFlow.Domain.Entidades;
using AutoFlow.Service.ViewsModel;

namespace AutoFlow.Service.Interface
{
    public interface IClienteService
    {
        Task<ClienteListaVM> AdicionarSalvar(ClienteVM clienteVM);
        Task<ClienteListaVM> AtualizarCliente (ClienteVM clienteVM);
        Task MarcarStatusDeletadoClienteVeiculos(int Id);
        Task<PagedResult<ClienteListaVM>> ObterClientesPaginadosAsync(int pagina, int quantidade, string nome, int? tipoDocumento, string documento);
    }
}
