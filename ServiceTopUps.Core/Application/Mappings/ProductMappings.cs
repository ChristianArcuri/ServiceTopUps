using System;
using AutoMapper;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.Mappings
{
	public class ProductMappings : Profile
    {
		public ProductMappings()
		{
			CreateMap<ProductWithDescription, Product>()
				.ForMember(d => d.Maximum, m => m.MapFrom(s => new Price()
				{
                    CustomerFee = s.MaxCustomerFee,
                    DistributorFee = s.MaxDistributorFee,
                    ReceiveValue = s.MaxReceiveValue,
                    ReceiveCurrencyIso = s.MaxReceiveCurrencyIso,
                    ReceiveValueExcludingTax = s.MaxReceiveValueExcludingTax,
                    TaxRate = s.MaxTaxRate,
                    SendValue = s.MaxSendValue,
                    SendCurrencyIso = s.MaxSendCurrencyIso
                }))
                .ForMember(d => d.Minimum, m => m.MapFrom(s => new Price()
                {
                    CustomerFee = s.MinCustomerFee,
                    DistributorFee = s.MinDistributorFee,
                    ReceiveValue = s.MinReceiveValue,
                    ReceiveCurrencyIso = s.MinReceiveCurrencyIso,
                    ReceiveValueExcludingTax = s.MinReceiveValueExcludingTax,
                    TaxRate = s.MinTaxRate,
                    SendValue = s.MinSendValue,
                    SendCurrencyIso = s.MinSendCurrencyIso
                }))
                .ForMember(d=> d.SettingDefinitions, m => m.MapFrom(s=>s.SettingDefinitions));

            CreateMap<SettingDefinitionDto, SettingDefinition>()
                .ForMember(d => d.Name, m => m.MapFrom(s => s.SettingDefinitionName))
                .ForMember(d => d.Description, m => m.MapFrom(s => s.SettingDefinitionDescription))
                .ForMember(d => d.IsMandatory, m => m.MapFrom(s => s.SettingDefinitionMandatory));

        }
	}
}

