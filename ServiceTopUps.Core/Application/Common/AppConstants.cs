namespace ServiceTopUps.Core.Application.Common
{
    public static class AppConstants
    {
        public const int ProductId = 2;
        public const int DefaultPartnerId = 1; // Default partner
        public const string SkipThirdPartyServices = nameof(SkipThirdPartyServices);
        public const string PartnerId = "PartnerId";
        public const string ChannelId = "ChannelId";

        public const string HtmlTemplatesPath = "Application/HtmlTemplates";

        public const string HtmlVariableDelimeter = "##";

        public static int CacheExpirationIn24Hours => 1440;

        public static string TopUpReceiptSubject = nameof(TopUpReceiptSubject);
        public static string UnexpectedError = "An unexpected error has ocurred";

        public static class ConnectionStrings
        {
            public static string Wiresearch = nameof(Wiresearch);
            public static string TopUpsTransac = nameof(TopUpsTransac);
            public static string TopUpsCatalogs = nameof(TopUpsCatalogs);
        }

        public static string ReceiptTemplate = nameof(ReceiptTemplate);
        public static string ConfigParamKey = "ConfigParam";
        public static class Api
        {

            public static class Foundation
            {
                public const string Key = "TopUps";
                public const string ApiMessages = "ApiMessages";
                public const int Id = 15; // Add Foundation in Table in Wiresearch
            }

            public static class SwitchChannels
            {
                public const string Key = "SwitchChannels";
            }
            public static class Partners
            {
                public const string Key = "Partners";
            }

            public static class DingEndpoints
            {
                public const string Key = "Ding";
                public const string GetProviders = "/GetProviders";
                public const string EstimatePrices = "/EstimatePrices";
                public const string GetProducts = "/GetProducts";
                public const string SendTransfer = "/SendTransfer";
                public const string AccountLookup = "/GetAccountLookup";
                public const string ListTransferRecords = "/ListTransferRecords";
            }
            public static class Auth0
            {
                public const string TokenKey = "Auth0TokenModel";
                public const string ConfigurationKey = "Auth0TokenConfiguration";
            }
            public static class Location
            {
                public const int ProductId = 2;
                public const string Endpoint = "/location/api/location";
                public const string Url = "LocationApiUrl";
                public const string Key = "TopUpsLocationModel";
            }
            public static class Payment
            {

                public const string PaymentEndpoint = "/payments/api/payment/v2";
                public const string RefundEndpoint = "/payments/api/payment/refund";
                public const string AUTHORIZED = nameof(AUTHORIZED);
                public const string COLLECTED = nameof(COLLECTED);
                public const string DECLINED = nameof(DECLINED);
            }
            public static class Refund
            {
                public const string RefundUrl = nameof(RefundUrl);
                public const string PENDING = nameof(PENDING);
            }
            public static class Apim
            {
                public const string ApiManagerConfiguration = nameof(ApiManagerConfiguration);
            }
        }
        public static class Receipt
        {
            public const string PartnerDataKey = "PartnerReceiptData";
            public const string SupplierDataKey = "SupplierReceiptData";
            public const string PromoCodeKey = "PromoCodeData";

            public const string PeriodDescription = " Days / Días";
        }
        public const string GetHealthStatusError = "Unexpected error ocurrs getting health status";

        public static class ProcessingStates
        {
            public const string Complete = nameof(Complete);
            public const string Failed = nameof(Failed);
            public const string Pending = nameof(Pending);
        }
        public static class Regex
        {
            public const string Ipv6 = @"((^\s*((([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5]))\s*$)|(^\s*((([0-9A-Fa-f]{1,4}:){7}([0-9A-Fa-f]{1,4}|:))|(([0-9A-Fa-f]{1,4}:){6}(:[0-9A-Fa-f]{1,4}|((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})|:))|(([0-9A-Fa-f]{1,4}:){5}(((:[0-9A-Fa-f]{1,4}){1,2})|:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})|:))|(([0-9A-Fa-f]{1,4}:){4}(((:[0-9A-Fa-f]{1,4}){1,3})|((:[0-9A-Fa-f]{1,4})?:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){3}(((:[0-9A-Fa-f]{1,4}){1,4})|((:[0-9A-Fa-f]{1,4}){0,2}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){2}(((:[0-9A-Fa-f]{1,4}){1,5})|((:[0-9A-Fa-f]{1,4}){0,3}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){1}(((:[0-9A-Fa-f]{1,4}){1,6})|((:[0-9A-Fa-f]{1,4}){0,4}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(:(((:[0-9A-Fa-f]{1,4}){1,7})|((:[0-9A-Fa-f]{1,4}){0,5}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:)))(%.+)?\s*$))";
            public const string Latitude = @"^(\+|-)?(?:90(?:(?:\.0{1,20})?)|(?:[0-9]|[1-8][0-9])(?:(?:\.[0-9]{1,20})?))$";
            public const string Longitude = @"^(\+|-)?(?:180(?:(?:\.0{1,20})?)|(?:[0-9]|[1-9][0-9]|1[0-7][0-9])(?:(?:\.[0-9]{1,20})?))$";
            public const string OnlyDigits = @"\d+";
        }
    }
}
