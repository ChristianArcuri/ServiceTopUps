using System;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.Response
{
	public class RecommendedProvidersQueryResponse
	{
		public IEnumerable<Provider> Providers {get; set;}
	}
}

