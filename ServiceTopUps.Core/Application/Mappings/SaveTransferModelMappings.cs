using System;
using AutoMapper;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Transaction;
using ServiceTopUps.Core.Entities.Wiresearch;
using ServiceTopUps.Core.Entities.WireTransac;

namespace ServiceTopUps.Core.Application.Mappings
{
	public class SaveTransferModelMappings : Profile
    {
		public SaveTransferModelMappings()
		{
			CreateMap<SendTransferCommand, CreateTransactionModel>()
				.ForMember(d=> d.ReceiverPhoneNumber, m=> m.MapFrom(s=> s.AccountNumber));
			CreateMap<Sender, CreateTransactionModel>()
				.ForMember(d => d.SenderEmailAddress, m => m.MapFrom(s => s.SndEmail));
			CreateMap<ProductInfo, CreateTransactionModel>()
				.ForMember(d => d.OriginCurrency, m => m.MapFrom(s => s.SendCurrency))
                .ForMember(d => d.CurrencyCode, m => m.MapFrom(s => s.ReceiveCurrency));
			CreateMap<LocationModel, CreateTransactionModel>()
				.ForMember(d => d.OriginCountry, m => m.MapFrom(s => s.OrigCountryName))
				.ForMember(d => d.OriginState, m => m.MapFrom(s => s.StateName));
			CreateMap<UserPaymentMethodInfo, CreatePaymentModel>()
                .ForMember(d => d.PaymentMethodId, m => m.MapFrom(d => d.UserPaymentMethodInfoId))
				.ForMember(d => d.NameOnCard, m => m.MapFrom(d => d.NameOnTheCard))
				.ForMember(d => d.LastFour, m => m.MapFrom(d => d.LastFourOfCard));
			CreateMap<CreateTransactionResult, CreatePaymentModel>();
			CreateMap<TransferRecord, TransferRecordDto>();
		}
    }
}

