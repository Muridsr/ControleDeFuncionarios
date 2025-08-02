using ControleDeFuncionarios.Entities;
using ControleDeFuncionarios.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Controllers
{
    public class FuncionarioController
    {
        public void CadastrarFuncionario()
        {
            Console.WriteLine("\n*** CADASTRO DE FUNCIONARIO: ***");

            var funcionario = new Funcionario();

            Console.Write(" NOME DO FUNCIONARIO..........");
            funcionario.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("CPF......................:");
            funcionario.Cpf = Console.ReadLine() ?? string.Empty;

            Console.Write("DATA DE ADMISSÃO...................:");
            var data = Console.ReadLine() ?? string.Empty;

            if (DateTime.TryParseExact (data, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dataAdmissao))
            {
                funcionario.DataAdmissao = dataAdmissao;
            }
            else
            {
                Console.WriteLine("\nData de admissão invalida.");
                return; //Finalizar o método
            }

            Console.Write("LOGRADOURO.........................");
            funcionario.Endereco.Logradouro = Console.ReadLine() ?? string.Empty;

            Console.Write("NUMERO.........................");
            funcionario.Endereco.Numero = Console.ReadLine() ?? string.Empty;

            Console.Write("COMPLEMENTO.........................");
            funcionario.Endereco.Complemento = Console.ReadLine() ?? string.Empty;

            Console.Write("BAIRRO.........................");
            funcionario.Endereco.Bairro = Console.ReadLine() ?? string.Empty;

            Console.Write("CIDADE.........................");
            funcionario.Endereco.Cidade = Console.ReadLine() ?? string.Empty;

            Console.Write("ESTADO.........................");
            funcionario.Endereco.Estado = Console.ReadLine() ?? string.Empty;

            Console.Write("CEP.........................");
            funcionario.Endereco.Cep = Console.ReadLine() ?? string.Empty;

            #region Validar os dados

            var result = new List<ValidationResult>();
            var context = new ValidationContext(funcionario);
            var isValid = Validator.TryValidateObject(funcionario, context, result);

            if (!isValid)//Se há erros de validação
            {
                foreach (var item in result)
                {
                    Console.WriteLine("\n" + item.ErrorMessage);
                }

                return; //Finalizar o método
            }

            #endregion


            #region Exportar os dados

            var funcionarioRepository = new FuncionarioRepository();

            funcionarioRepository.ExportarParaBancoDeDados(funcionario);
            funcionarioRepository.ExportarParaJson(funcionario);

            Console.WriteLine("\nDADOS GRAVADOS COM SUCESSO");


            #endregion
        }
    }
}
