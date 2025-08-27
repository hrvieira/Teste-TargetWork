using Cadastro.ViewModels;
using System.Collections.Generic;

namespace Cadastro.Interfaces
{
     public interface IProductViewModelService
     {
          List<ProductViewModel> GetAllProducts();
          ProductViewModel Get(int id);
          void Insert(ProductViewModel viewModel);
          void Update(ProductViewModel viewModel);
          void Delete(int id);
     }
}