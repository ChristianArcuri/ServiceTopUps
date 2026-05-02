using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Persistence.Repositories.TopUps
{
	public class ProductsRepository : IProductsRepository
    {
        private ITopUpsCatalogsConnection _connection;
        public ProductsRepository(ITopUpsCatalogsConnection connection)
		{
            _connection = connection;
		}

        public async Task<ProductReceiptInfo> GetProductForReceiptAsync(int productId, int languageId)
        {
            return await _connection.QueryFirstOrDefaultAsync<ProductReceiptInfo>(StoredProcedures.GetProductForReceipt, new { productId, languageId }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<ProductWithDescription>> GetByProviderWithDescriptionAsync(string providerCode, int languageId)
        {
            var products = await _connection.QueryAsync<ProductWithDescription, SettingDefinitionDto, ProductWithDescription>(StoredProcedures.WebApi_GetProductsByProvider, (product, settingDefinition) => {
                if(settingDefinition is not null)product.SettingDefinitions.Add(settingDefinition);
                return product;
            }, new { ProviderCode= providerCode, LanguageId = languageId },
            _connection.GetTransaction(false),
            commandType: System.Data.CommandType.StoredProcedure,
            splitOn: "SettingDefinitionId");
            return products;
        }

        public async Task<IEnumerable<Bundle>> GetProductsBundlesAsync(string skuCode)
        {
            return await _connection.QueryAsync<Bundle>(StoredProcedures.WebApi_GetBundles, new { SkuCode = skuCode }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
        public async Task<ProductInfo> GetProductInfoForSaveTransferAsync(string skuCode)
        {
            return await _connection.QueryFirstOrDefaultAsync<ProductInfo>(StoredProcedures.GetProductInfoForSaveTransfer, new { skuCode }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

