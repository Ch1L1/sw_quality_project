using AutoMapper;
using BusinessLayer.Models;
using DAL.Entities;

namespace BusinessLayer.Mapping;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // FundHolding → HoldingDTO
        CreateMap<FundHolding, HoldingDTO>()
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company!.Name))
            .ForMember(dest => dest.Ticker, opt => opt.MapFrom(src => src.Company!.Ticker))
            .ForMember(dest => dest.Shares, opt => opt.MapFrom(src => src.Shares))
            .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight));

        // HoldingDTO → FundHolding (optional, but harder because you can't directly map nested entities)
        CreateMap<HoldingDTO, FundHolding>()
            .ForMember(dest => dest.Shares, opt => opt.MapFrom(src => src.Shares))
            .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
            .ForMember(dest => dest.Company, opt => opt.Ignore()) // you likely resolve it manually elsewhere
            .ForMember(dest => dest.CompanyId, opt => opt.Ignore()) // same here
            .ForMember(dest => dest.Dataset, opt => opt.Ignore())
            .ForMember(dest => dest.DatasetId, opt => opt.Ignore());

        CreateMap<Dataset, DatasetDTO>()
            .ForMember(dest => dest.Holdings, opt => opt.MapFrom(src => src.Holdings));

        CreateMap<DatasetDTO, Dataset>()
            .ForMember(dest => dest.Holdings, opt => opt.MapFrom(src => src.Holdings));
    }

}

