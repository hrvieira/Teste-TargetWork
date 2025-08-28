using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cadastro.ViewModels
{
     public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome do produto é obrigatório.")]
        [StringLength(100, ErrorMessage = "O campo Nome deve ter no máximo 100 caracteres.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O Valor do produto é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O campo Valor deve ser maior que zero.")]
        public decimal Value { get; set; }

        public bool Available { get; set; }

        [Required(ErrorMessage = "ID do Cliente é obrigatório.")]
        [Display(Name = "ID do Cliente")]
        public int ClientId { get; set; }

        [Display(Name = "Cliente")]
        public string ClientName { get; set; }

        public IEnumerable<SelectListItem> Clients { get; set; }
    }
}
