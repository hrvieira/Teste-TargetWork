using AutoMapper;
using Cadastro.Domain.Interfaces;
using Cadastro.Interfaces;
using Cadastro.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Cadastro.Services
{
    public class ProductViewModelService : IProductViewModelService
    {
        private readonly IProductRepository _productRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IMapper _mapper;

        public ProductViewModelService(IProductRepository productRepository, IClientRepository clientRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _clientRepository = clientRepository;
            _mapper = mapper;
        }

        public void Delete(int id)
        {
            _productRepository.Delete(id);
        }

        public ProductViewModel Get(int id)
        {
            var product = _productRepository.Get(id);            
            if (product != null)
            {
                var client = _clientRepository.Get(product.ClientId);
                if (client != null)
                {
                    product.Client = client;
                }
            }
            return _mapper.Map<ProductViewModel>(product);
        }

        public List<ProductViewModel> GetAll()
        {
            var products = _productRepository.GetAll();
            foreach (var item in products)
            {
                var client = _clientRepository.Get(item.ClientId);
                if (client != null)
                {
                   item.Client = client;
                }
            }
            return _mapper.Map<List<ProductViewModel>>(products);
        }

        public void Insert(ProductViewModel viewModel)
        {
            var product = _mapper.Map<Domain.Entities.Product>(viewModel);
            _productRepository.Insert(product);
        }

        public void Update(ProductViewModel viewModel)
        {
            var product = _mapper.Map<Domain.Entities.Product>(viewModel);
            _productRepository.Update(product);
        }

        public IEnumerable<SelectListItem> GetClientsForDropdown()
        {
            var clients = _clientRepository.GetAll();
            return clients.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.Name} {c.LastName}"
            }).ToList();
        }
    }
}