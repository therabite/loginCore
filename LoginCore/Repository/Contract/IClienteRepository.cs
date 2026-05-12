using LoginCore.Models;
using X.PagedList;

namespace LoginCore.Repository.Contract
{
    public interface IClienteRepository
    {
        Cliente Login(string Email, string Senha);

        void Cadastrar (Cliente cliente);
        void Atualizar(Cliente cliente);
        void Excluir (Cliente cliente);

        Cliente ObterCliente(int id);
        IEnumerable<Cliente> ObterTodosClientes();
        IPagedList<Cliente> ObterTodosClientes(int? pagina, string pesquisa);
    }
}
