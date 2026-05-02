using System;
using AutoMapper;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Response;

namespace ServiceTopUps.Core.Application.Mappings
{
	public class PricingMappings : Profile
	{
		public PricingMappings()
		{
			CreateMap<Price, EstimatePricesQueryResponse>();
		}
	}
}

