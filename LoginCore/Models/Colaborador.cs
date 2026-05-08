using System.ComponentModel.DataAnnotations;

namespace LoginCore.Models
{
    public class Colaborador
    {
        [Display(Name = "Código")]
        public string Id { get; set; }

        [Display(Name = "Nome e Sobrenome")]
        [Required(ErrorMessage = "O nome completo é obrigatório")]
        public string nome { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "O email não é válido")]
        [RegularExpression(".+\\@.+\\..+", ErrorMessage = "Informe um email válido")]
        public string email { get; set; }

        [Display(Name = "Senha")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(8, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 8 caracteres")]
        public string senha { get; set; }

        /*
          Tipo ColaboradorTipoConstant
        */

        [Display(Name ="Tipo")]
        [Required(ErrorMessage ="O tipo é obrigatório")]
        public string tipo { get; set; }
    }
}
