using AutoFlow.Domain.Entidades;
using AutoFlow.Service.ViewsModel;

namespace AutoFlow.Service.Interface
{
    public interface IClienteService
    {
        Task<ClienteVM> AdicionarSalvar(ClienteVM clienteVM);
        Task<IEnumerable<ClienteVM>> ObterTodosClientesEVeiculos(); 
        Task<IEnumerable<ClienteVM>> ObterTodos();
        Task<ClienteVM> ObterClientePorId(int Id);
        Task<ClienteVM> AtualizarCliente (ClienteVM clienteVM);
        Task MarcarStatusDeletadoClienteVeiculos(int Id);
        Task MarcarComoDeletado(ClienteVM clienteVM);
        Task<PagedResult<ClienteListaVM>> ObterClientesPaginadosAsync(int pagina, int quantidade, string nome, int? tipoDocumento, string documento);
    }
}
