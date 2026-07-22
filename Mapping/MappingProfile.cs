using AutoMapper;
using KrishIndustriesApi.DTOs;
using KrishIndustriesApi.Models;

namespace KrishIndustriesApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CategoryDto, Category>();
        CreateMap<EnquiryDto, Enquiry>();
        CreateMap<QuoteDto, QuoteRequest>();
        CreateMap<ProductDto, Product>().ForMember(x => x.Images, o => o.Ignore());
        CreateMap<ProjectDto, Project>().ForMember(x => x.Images, o => o.Ignore());
    }
}
