using System;
using System.Text.RegularExpressions;
using AutoMapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Entities.TopUps;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Core.Application.Mappings
{
	public class TopUpsReceiptModelMappings : Profile
    {
        public TopUpsReceiptModelMappings()
        {
			CreateMap<TransactionReceiptInfo, TopUpsReceiptModel>()
				.ForMember(d=> d.PinNumber, m=> m.MapFrom(s=> s.SupplierTransactionConfirmationId))
				.ForMember(d=> d.Amount, m=> m.MapFrom(s=> Math.Round(s.Amount, 2)))
                .ForMember(d => d.Fee, m => m.MapFrom(s => Math.Round(s.Fee, 2)))
                .ForMember(d => d.TotalAmount, m => m.MapFrom(s => Math.Round(s.TotalAmount, 2)));
			CreateMap<Provider, TopUpsReceiptModel>().ForMember(d => d.Provider, m => m.MapFrom(s => s.Name));
			CreateMap<ProductReceiptInfo, TopUpsReceiptModel>()
				.ForMember(d => d.Provider, m => m.MapFrom(s => s.ProviderName))
				.ForMember(d => d.ValidityPeriod, m => m.MapFrom(s => string.IsNullOrEmpty(s.ValidityPeriodIso) ? string.Empty : Regex.Match(s.ValidityPeriodIso, AppConstants.Regex.OnlyDigits).Value + AppConstants.Receipt.PeriodDescription));
				
            CreateMap<Receiver, TopUpsReceiptModel>()
				.ForMember(d => d.RecipientPhone, m => m.MapFrom(s => s.RcvPhone));
			CreateMap<LegalEntity, TopUpsReceiptModel>();
		}
	}
}

