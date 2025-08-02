using ControleDeFuncionarios.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Repositories
{
    public class FuncionarioRepository
    {
        public void ExportarParaBancoDeDados( Funcionario funcionario)
        {
            //Mapeando a connectionstring do banco de dados
            var connectionString =
                "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDFuncionarios;Integrated Security=True;";
            using (var connection = new SqlConnection(connectionString))
            {
                //Executando a stored procedure do banco de dados
                connection.Execute("SP_INSERIR_FUNCIONARIO", new
                {
                    @NOME = funcionario.Nome,
                    @CPF = funcionario.Cpf,
                    @DATAADMISSAO = funcionario.DataAdmissao,
                    @LOGRADOURO = funcionario.Endereco.Logradouro,
                    @NUMERO = funcionario.Endereco.Numero,
                    @COMPLEMENTO = funcionario.Endereco.Complemento,
                    @BAIRRO = funcionario.Endereco.Bairro,
                    @CIDADE = funcionario.Endereco.Cidade,
                    @ESTADO = funcionario.Endereco.Estado,
                    @CEP = funcionario.Endereco.Cep

                },
                commandType: System.Data.CommandType.StoredProcedure);
            }
        }

        public void ExportarParaJson(Funcionario funcionario) 
        {
            //Serializar (Transformar) os dados do funcionario para o formato JSON    
            var json = JsonConvert.SerializeObject(funcionario, Formatting.Indented);

            //Abrindo um arquivo para gravação
            using (var streamWriter = new StreamWriter($"c:\\temp\\funcionario_{funcionario.Id}.json"))
            {
                streamWriter.WriteLine(json);
            }
        }
    }
}
