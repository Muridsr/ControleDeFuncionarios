using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeFuncionarios.Entities
{
    public class Endereco
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Por Favor, informe o Logradouro")]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por Favor, informe o Numero")]
        public string Numero { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por Favor, informe o Complemento")]
        public string Complemento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por Favor, informe o Bairro")]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por Favor, informe a Cidade")]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por Favor, informe o Estado")]
        public string Estado { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por Favor, informe o Cep")]
        public string Cep { get; set; } = string.Empty;
       
    }
}
