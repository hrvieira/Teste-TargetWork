using Cadastro.Interfaces;
using Cadastro.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Cadastro.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductViewModelService _productViewModelService;

        public ProductsController(IProductViewModelService productViewModelService)
        {
            _productViewModelService = productViewModelService;
        }

        public IActionResult Index()
        {
            var model = _productViewModelService.GetAll(); 
            return View(model);
        }

        public IActionResult Details(int id)
        {
            var product = _productViewModelService.Get(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult Create()
        {
            var viewModel = new ProductViewModel
            {
                Clients = _productViewModelService.GetClientsForDropdown()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                _productViewModelService.Insert(productViewModel);
                return RedirectToAction(nameof(Index));
            }

            productViewModel.Clients = _productViewModelService.GetClientsForDropdown();
            return View(productViewModel);
        }

        public IActionResult Edit(int id)
        {
            var product = _productViewModelService.Get(id);
            if (product == null)
            {
                return NotFound();
            }
            product.Clients = _productViewModelService.GetClientsForDropdown();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ProductViewModel productViewModel)
        {
            if (id != productViewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _productViewModelService.Update(productViewModel);
                return RedirectToAction(nameof(Index));
            }
            productViewModel.Clients = _productViewModelService.GetClientsForDropdown();
            return View(productViewModel);
        }

        public IActionResult Delete(int id)
        {
            var product = _productViewModelService.Get(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _productViewModelService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}