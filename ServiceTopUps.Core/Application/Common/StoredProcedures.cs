namespace ServiceTopUps.Core.Application.Common
{
    public static class StoredProcedures
	{
		public const string WebApi_GetPartners = nameof(WebApi_GetPartners);
		public const string WebApi_GetChannels = nameof(WebApi_GetChannels);
		public const string WebApi_GetMessages = nameof(WebApi_GetMessages);
		public const string WebApi_GetConfiguration = nameof(WebApi_GetConfiguration);
		public const string GetTransactionForReceipt = nameof(GetTransactionForReceipt);
		public const string WebApi_GetProviderById = nameof(WebApi_GetProviderById);
        public const string WebApi_GetProviderByCode = nameof(WebApi_GetProviderByCode);
        public const string WebApi_GetProviders = nameof(WebApi_GetProviders);
        public const string GetProductForReceipt = nameof(GetProductForReceipt);
		public const string WebApi_GetProductsByProvider = nameof(WebApi_GetProductsByProvider);
		public const string WebApi_GetReceiver = nameof(WebApi_GetReceiver);
		public const string WebApi_GetAgencyLegalEntity = nameof(WebApi_GetAgencyLegalEntity);
		public const string WebApi_GetBundles = nameof(WebApi_GetBundles);
		public const string CreateTransaction = nameof(CreateTransaction);
		public const string CompleteTransaction = nameof(CompleteTransaction);
		public const string GetProductInfoForSaveTransfer = nameof(GetProductInfoForSaveTransfer);
		public const string GetConfigParam = nameof(GetConfigParam);
        public const string GetConfigParamByPartner = nameof(GetConfigParamByPartner);
        public const string TopUps_Insert_Receiver = nameof(TopUps_Insert_Receiver);
		public const string LinkRecipient = nameof(LinkRecipient);
        public const string WebApi_GetSenderByWebAgentUserId = nameof(WebApi_GetSenderByWebAgentUserId);
		public const string WebApi_GetCountriesWithAdditionalIdi = nameof(WebApi_GetCountriesWithAdditionalIdi);
		public const string CreateRecipient = nameof(CreateRecipient);
		public const string WebApi_GetAgencyByState = nameof(WebApi_GetAgencyByState);
		public const string GetUserPaymentMethod = nameof(GetUserPaymentMethod);
		public const string CreatePayment = nameof(CreatePayment);
		public const string UpdateTransactionStatus = nameof(UpdateTransactionStatus);
		public const string GetReceiptDisclaimer = nameof(GetReceiptDisclaimer);
		public const string WebApi_GetPaymentMethodDescription = nameof(WebApi_GetPaymentMethodDescription);
		public const string WebApi_GetUserById = nameof(WebApi_GetUserById);
		public const string UserHasTopUps = nameof(UserHasTopUps);

    }
}

