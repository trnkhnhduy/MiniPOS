using AutoMapper;
using MiniPOS.Entities;
using MiniPOS.Models;

namespace MiniPOS.Profiles
{
    public class MiniPOSProfile: Profile
    {
        public MiniPOSProfile()
        {
            CreateMap<Entities.Customer, Models.CustomerDto>();
            CreateMap<Models.CustomerForCreation, Entities.Customer>();
            CreateMap<Models.CustomerForUpdate, Entities.Customer>();

            CreateMap<Entities.Bill, Models.BillDto>();
            CreateMap<Models.BillForCreation, Entities.Bill>();


            CreateMap<Entities.Invoice, Models.InvoiceDto>();
            CreateMap<Models.InvoiceForCreation, Entities.Invoice>();
            CreateMap<Models.InvoiceForUpdate, Entities.Invoice>();

            CreateMap<Entities.Item, Models.ItemDto>().ForMember(dest => dest.OrderQuantity, opt => opt.MapFrom(src => src.OrderQuantity));
            CreateMap<Models.ItemForCreation, Entities.Item>().ForMember(dest => dest.OrderQuantity, opt => opt.MapFrom(src => src.OrderQuantity));
            CreateMap<Models.ItemForUpdate, Entities.Item>();

            CreateMap<Entities.Order, Models.OrderDto>();
            CreateMap<Entities.Product, Models.ProductDto>();
            CreateMap<Models.ProductForUpdate, Entities.Product>();
            CreateMap<Models.ProductForCreation, Entities.Product>();
            CreateMap<Models.OrderForCreation, Entities.Order>();

           
        }
    }
}
