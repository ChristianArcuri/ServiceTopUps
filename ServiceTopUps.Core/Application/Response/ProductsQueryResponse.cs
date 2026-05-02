using System;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.Response
{
	public class ProductsQueryResponse
	{
		public IEnumerable<Product> Products { get; set; }
		public IEnumerable<Bundle> Bundles { get; set; }
	}
}

