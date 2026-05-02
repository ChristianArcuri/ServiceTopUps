using AutoMapper;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.Mappings
{
    public class CountryMappings : Profile
    {
        public CountryMappings()
        {
            CreateMap<CountryWithAdditionalIdi, CountryResponse>()
                .ForMember(o => o.MinimumLength, m => m.MapFrom(i => i.IdiminimumLength))
                .ForMember(o => o.MaximumLength, m => m.MapFrom(i => i.IdimaximumLength))
                .ForMember(o => o.CountryCode, m => m.MapFrom(i => i.IdicountryCode))
                .ForMember(o => o.InternationalDialingInformation, m => m.MapFrom(i => i.AdditionalIdi))
                ;

            CreateMap<AdditionalIdiDto, AdditionalIdiResponse>()
                .ForMember(o => o.Id, m => m.MapFrom(i => i.AdditionalIdiId))
                .ForMember(o => o.MinimumLength, m => m.MapFrom(i => i.AdditionalIdiMinLength))
                .ForMember(o => o.MaximumLength, m => m.MapFrom(i => i.AdditionalIdiMaxLength))
                .ForMember(o => o.Prefix, m => m.MapFrom(i => i.AdditionalIdiPrefix))
                ;
        }
    }
}
