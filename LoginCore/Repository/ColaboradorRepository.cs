using System.Data;
using LoginCore.Models;
using LoginCore.Models.Constant;
using LoginCore.Repository.Contract;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using X.PagedList;
using X.PagedList.Extensions;

namespace LoginCore.Repository
{
    public class ColaboradorRepository : IColaboradorRepository
    {
        private readonly string _conexaoMySQL;
        IConfiguration _conf;
        public ColaboradorRepository(IConfiguration conf)
        {
            _conexaoMySQL = conf.GetConnectionString("ConexaoMySQL");
            _conf = conf;
        }

        public void Atualizar(Colaborador colaborador)
        {
            string Tipo = ColaboradorTipoConstant.Comum;
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("update Colaborador set Nome=@Nome, " +
                    "Email=@Email, Senha=@Senha, Tipo=@Tipo Where Id=@Id", conexao);

                cmd.Parameters.Add("@Id", MySqlDbType.VarChar).Value = colaborador.Id;
                cmd.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = colaborador.nome;
                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = colaborador.email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = colaborador.senha;
                cmd.Parameters.Add("@Tipo", MySqlDbType.VarChar).Value = Tipo;
                cmd.ExecuteNonQuery();
                conexao.Close();
            }
        }

        public void AtualizarSenha(Colaborador colaborador)
        {
            throw new NotImplementedException();
        }

        public void Cadastrar(Colaborador colaborador)
        {
            string Comum = ColaboradorTipoConstant.Comum;
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand("insert into Colaborador(Nome,CPF,Telefone,Email,Senha,Tipo) values (@Nome,@CPF,@Telefone,@Email,@Senha,@Tipo)", conexao);

                cmd.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = colaborador.nome;
                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = colaborador.email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = colaborador.senha;
                cmd.Parameters.Add("@Tipo", MySqlDbType.VarChar).Value = Comum;

                cmd.ExecuteNonQuery();
                conexao.Close();
            }
        }

        public void Excluir(int Id)
        {
            throw new NotImplementedException();
        }

        public Colaborador Login(string Email, string Senha)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand("select * from Colaborador where Email = @Email and Senha = @Senha", conexao);

                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = Email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = Senha;

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                MySqlDataReader dr;

                Colaborador colaborador = new Colaborador();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dr.Read())
                {
                    colaborador.Id = Convert.ToInt32(dr["Id"]);
                    colaborador.nome = Convert.ToString(dr["Nome"]);
                    colaborador.email = Convert.ToString(dr["Email"]);
                    colaborador.senha = Convert.ToString(dr["Senha"]);
                    colaborador.tipo = Convert.ToString(dr["Tipo"]);
                }
                return colaborador;
            }
        }

        public Colaborador ObterColaborador(int Id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM Colaborador WHERE Id=@Id", conexao);
                cmd.Parameters.AddWithValue("@Id", Id);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                MySqlDataReader dr;

                Colaborador colaborador = new Colaborador();

                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dr.Read())
                {
                    colaborador.Id = Convert.ToInt32(dr["Id"]);
                    colaborador.nome = Convert.ToString(dr["Nome"]);
                    colaborador.email = Convert.ToString(dr["Email"]);
                    colaborador.senha = Convert.ToString(dr["Senha"]);
                    colaborador.tipo = Convert.ToString(dr["Tipo"]);
                }
                return colaborador;
            }

        }

        public List<Colaborador> ObterColaboradorPorEmail(string email)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Colaborador> ObterTodosColaboradores()
        {
            List<Colaborador> colabList = new List<Colaborador>();
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * from colaborador", conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable  dt = new DataTable();

                da.Fill(dt);
                conexao.Close();

                foreach(DataRow dr in dt.Rows)
                {
                    colabList.Add(
                        new Colaborador
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            nome = Convert.ToString(dr["Nome"]),
                            email = Convert.ToString(dr["Email"]),
                            senha = Convert.ToString(dr["Senha"]),
                            tipo = Convert.ToString(dr["Tipo"])
                        });
                }
                return colabList;
            }
        }
        public IPagedList<Colaborador> ObterTodosColaboradores(int? pagina)
        {
            int RegistroPorPagina = _conf.GetValue<int>("RegistroPorPagina");

            int NumeroPagina = pagina ?? 1;
            List<Colaborador> ListCat = new List<Colaborador>();
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("select * from colaborador;", conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                conexao.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    ListCat.Add(
                        new Colaborador
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            nome = (string)(dr["Nome"]),
                            senha = (string)(dr["Senha"]),
                            email = (string)(dr["Email"]),
                            tipo = (string)(dr["Senha"])

                        });
                }
                return ListCat.ToPagedList<Colaborador>(NumeroPagina, RegistroPorPagina);
            }
        }
    }
}