using AutoMapper;
using Cadastro.Domain.Entities;
using Cadastro.ViewModels;

namespace Cadastro.Infrastructure.Web
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            // Mapeamento de Client (ida e volta) - Perfeito
            CreateMap<Client, ClientViewModel>().ReverseMap();

            // Mapeamento de Product para a TELA (ViewModel)
            CreateMap<Product, ProductViewModel>()
                .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client != null ? $"{src.Client.Name} {src.Client.LastName}" : ""));

            // Mapeamento da TELA (ViewModel) para Product (banco de dados)
            // Esta é a correção crucial.
            CreateMap<ProductViewModel, Product>()
                .ForMember(dest => dest.Client, opt => opt.Ignore()); // IGNORA o objeto Client
        }
    }
}