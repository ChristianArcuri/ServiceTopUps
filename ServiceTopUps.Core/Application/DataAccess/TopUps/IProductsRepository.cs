using System;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
	public interface IProductsRepository
	{
        Task<IEnumerable<ProductWithDescription>> GetByProviderWithDescriptionAsync(string providerCode, int languageId);
        Task<ProductReceiptInfo> GetProductForReceiptAsync(int productId, int languageId);
        Task<IEnumerable<Bundle>> GetProductsBundlesAsync(string skuCode);
        Task<ProductInfo> GetProductInfoForSaveTransferAsync(string skuCode);
    }
}

