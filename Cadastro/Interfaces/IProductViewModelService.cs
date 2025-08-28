using Cadastro.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Cadastro.Interfaces
{
     public interface IProductViewModelService
     {
          List<ProductViewModel> GetAll();
          ProductViewModel Get(int id);
          void Insert(ProductViewModel viewModel);
          void Update(ProductViewModel viewModel);
          void Delete(int id);
          IEnumerable<SelectListItem> GetClientsForDropdown();
     }
}