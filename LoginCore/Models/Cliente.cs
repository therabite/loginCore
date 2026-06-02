using System.ComponentModel.DataAnnotations;

namespace LoginCore.Models
{
    public class Cliente
    {
        [Display(Name = "Código", Description = "Código")]
        public int Id { get; set; }

        [Display(Name = "Nome completo", Description = "Nome completo")]
        [Required(ErrorMessage = "O nome completo é obrigatório")]
        public string nome { get; set; }

        [Display(Name = "Nascimento", Description = "Nascimento")]
        [Required(ErrorMessage = "A data de nascimento é obrigatória")]
        public string nascimento{ get; set; }

        [Display(Name = "Sexo", Description = "Sexo")]
        [StringLength(1, ErrorMessage = "Deve conter um caracter")]
        [Required(ErrorMessage = "O sexo é obrigatório")]
        public string sexo{ get; set; }

        [Display(Name = "CPF", Description = "CPF")]
        [Required(ErrorMessage = "O CPF é obrigatório")]
        public string cpf{ get; set; }

        [Display(Name = "Celular", Description = "Celular")]
        [Required(ErrorMessage = "O celular é obrigatório")]
        public string telefone { get; set; }

        [Display(Name = "Email", Description = "Email")]
        [EmailAddress(ErrorMessage = "O email não é válido")]
        [RegularExpression(".+\\@.+\\..+", ErrorMessage = "Informe um email válido")]
        public string email{ get; set; }

        [Display(Name = "Senha", Description = "Senha")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(8, MinimumLength =6, ErrorMessage = "A senha deve ter entre 6 e 10 caracteres")]
        public string senha { get; set; }

        [Display(Name = "Confirmação da Senha")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Senha tem que ser confirmada")]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 10 caracteres")]
        public string confirmacaoSenha { get; set; }

        [Display(Name = "Situacao", Description = "Situacao")]
        [Required(ErrorMessage = "A situação é obrigatória")]
        public string situacao { get; set; }

    }
}
