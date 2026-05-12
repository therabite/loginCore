using System.Data;
using System.Security.Cryptography;
using LoginCore.Models;
using LoginCore.Repository.Contract;
using MySql.Data.MySqlClient;
using X.PagedList;

namespace LoginCore.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly string _conexaoMySQL;
        IConfiguration _conf;
        public ClienteRepository(IConfiguration conf)
        {
            _conexaoMySQL = conf.GetConnectionString("ConexaoMySQL");
            _conf = conf;
        }

        public Cliente Login(string Email, string Senha)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("select * from cliente where Email = @Email and Senha = @Senha", conexao);
            
                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = Email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = Senha;

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                MySqlDataReader dr;

                Cliente cliente = new Cliente();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dr.Read()) 
                {
                    //cliente.Id = Convert.ToInt32(dr["Id"]);
                    cliente.nome = Convert.ToString(dr["Nome"]);
                    //cliente.nascimento = Convert.ToDateTime(dr["Nascimento"]);

                    cliente.sexo = Convert.ToString(dr["Sexo"]);
                    cliente.cpf = Convert.ToString(dr["Cpf"]);
                    cliente.telefone = Convert.ToString(dr["Telefone"]);
                    cliente.situacao = Convert.ToString(dr["Situacao"]);

                    cliente.email = Convert.ToString(dr["Email"]);
                    cliente.senha = Convert.ToString(dr["Senha"]);
                }   
                return cliente;
            } 

        }
        public void Cadastrar(Cliente cliente)
        {
            throw new NotImplementedException();
        }
        public void Atualizar(Cliente cliente)
        {
            throw new NotImplementedException();
        }
        public void Excluir(Cliente cliente)
        {
            throw new NotImplementedException();
        }

        public Cliente ObterCliente(int id)
        {
            throw new NotImplementedException();
        }
        public IEnumerable<Cliente> ObterTodosClientes()
        {
            List<Cliente> clilist = new List<Cliente>  ();
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
            }
        }
        public IPagedList<Cliente> ObterTodosClientes(int? pagina, string pesquisa)
        {
            throw new NotImplementedException();
        }
    }
}
