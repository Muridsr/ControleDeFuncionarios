using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Entities
{
    public class Funcionario
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MinLength(8,ErrorMessage = "Por favor, informe o mínimo {1} caracteres.")]
        [Required(ErrorMessage = "Por favor informe o Nome do Funcionario")]
        public string Nome { get; set; } = string.Empty;

        [RegularExpression("^[0-9] {11} $,", ErrorMessage = "O CPF deve conter 11 digito sem pontos ou traços")]
        [Required(ErrorMessage = "Por favor informe o CPF do Funcionario")]
        public string Cpf { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por favor, informe a data de admissão")]
        [DataType(DataType.Date, ErrorMessage ="Por favor, informe uma data válida.")]
        public DateTime DataAdmissao {  get; set; }

        #region Relacionamentos

        public Endereco Endereco { get; set; } = new();


        #endregion
    }
}
