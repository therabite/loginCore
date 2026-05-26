using System.Data;
using System.Diagnostics.CodeAnalysis;
using LoginCore.Models;
using LoginCore.Models.Constant;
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

        public void Atualizar(Cliente cliente)
        {
            string Situacao = SituacaoConstant.Ativo;
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("update Cliente set Nome=@Nome, Nascimento=@Nascimento, Sexo=@Sexo, CPF=@CPF, Telefone=@Telefone, Email=@Email, Senha=@Senha, Situacao=@Situacao WHERE Id=@Id", conexao);

                cmd.Parameters.Add("@Id", MySqlDbType.VarChar).Value = cliente.Id;
                cmd.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = cliente.nome;
                cmd.Parameters.Add("@Nascimento", MySqlDbType.DateTime).Value = cliente.nascimento.ToString('yyyy/MM/dd');
                cmd.Parameters.Add("@Sexo", MySqlDbType.VarChar).Value = cliente.sexo;
                cmd.Parameters.Add("@CPF", MySqlDbType.VarChar).Value = cliente.cpf;
                cmd.Parameters.Add("@Telefone", MySqlDbType.VarChar).Value = cliente.telefone;
                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = cliente.email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = cliente.senha;
                cmd.Parameters.Add("@Situacao", MySqlDbType.VarChar).Value = Situacao;
                cmd.ExecuteNonQuery();
                conexao.Close();
            }
        }

        public void Cadastrar(Cliente cliente)
        {
            string Situacao = SituacaoConstant.Ativo;

            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand("insert into Cliente(Nome,Nascimento,Sexo,CPF,Telefone,Email,Senha,Situacao) values (@Nome,@Nascimento,@Sexo,@CPF,@Telefone,@Email,@Senha,@Situacao)", conexao);

                cmd.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = cliente.nome;
                cmd.Parameters.Add("@Nascimento", MySqlDbType.DateTime).Value = cliente.nascimento.ToString('yyyy/MM/dd');
                cmd.Parameters.Add("@Sexo", MySqlDbType.VarChar).Value = cliente.sexo;
                cmd.Parameters.Add("@CPF", MySqlDbType.VarChar).Value = cliente.cpf;
                cmd.Parameters.Add("@Telefone", MySqlDbType.VarChar).Value = cliente.telefone;
                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = cliente.email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = cliente.senha;
                cmd.Parameters.Add("@Situacao", MySqlDbType.VarChar).Value = Situacao;

                cmd.ExecuteNonQuery();
                conexao.Close();
            }
        }

        public void Excluir(int Id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("delete from Cliente WHERE Id=@Id", conexao);
                cmd.Parameters.AddWithValue("@Id", Id);
                int i = cmd.ExecuteNonQuery();
                conexao.Close();
            }
        }

        public void Excluir(Cliente cliente)
        {
            throw new NotImplementedException();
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
                    cliente.Id = Convert.ToInt32(dr["Id"]);
                    cliente.nome = Convert.ToString(dr["Nome"]);
                    cliente.nascimento = Convert.ToDateTime(dr["Nascimento"]);

                    cliente.sexo = Convert.ToString(dr["Sexo"]);
                    cliente.cpf = Convert.ToString(dr["CPF"]);
                    cliente.telefone = Convert.ToString(dr["Telefone"]);
                    cliente.situacao = Convert.ToString(dr["Situacao"]);

                    cliente.email = Convert.ToString(dr["Email"]);
                    cliente.senha = Convert.ToString(dr["Senha"]);
                }
                return cliente;
            }
        }

        public Cliente ObterCliente(int Id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("select * from Cliente WHERE Id=@Id", conexao);
                cmd.Parameters.AddWithValue("@Id", Id);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                MySqlDataReader dr;

                Cliente cliente = new Cliente();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                while (dr.Read())
                {
                    cliente.Id = (Int32)(dr["id"]);
                    cliente.nome = (string)(dr["Nome"]);
                    cliente.nascimento = (DateTime)(dr["Nascimento"]);
                    cliente.sexo = (string)(dr["Sexo"]);
                    cliente.cpf = (string)(dr["CPF"]);
                    cliente.telefone = (string)(dr["Telefone"]);
                    cliente.email = (string)(dr["Email"]);
                    cliente.senha = (string)(dr["Senha"]);
                    cliente.situacao = (string)(dr["Situacao"]);
                }
                return cliente;
            }
        }

        public IEnumerable<Cliente> ObterTodosClientes()
        {
            List<Cliente> cliList = new List<Cliente>();
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM CLIENTE", conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                conexao.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    cliList.Add(
                        new Cliente
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            nome = (string)(dr["Nome"]),
                            nascimento = Convert.ToDateTime(dr["Nascimento"]),
                            sexo = Convert.ToString(dr["Sexo"]),
                            cpf = Convert.ToString(dr["CPF"]),
                            telefone = Convert.ToString(dr["Telefone"]),
                            email = Convert.ToString(dr["Email"]),
                            senha = Convert.ToString(dr["Senha"]),
                            situacao = Convert.ToString(dr["Situacao"])
                        }
                        );
                }
                return cliList;
            }
        }

        public IPagedList<Cliente> ObterTodosClientes(int? pagina, string pesquisa)
        {
            throw new NotImplementedException();
        }
    }
}