namespace ServiceTopUps.Core.Application.Response
{
    public class GetCountriesQueryResponse
    {
        public IEnumerable<CountryResponse> CountryResponse { get; set; }
    }

    public class CountryResponse
    {
        public int Id { get; set; }
        public string Iso { get; set; }
        public string Name { get; set; }
        public int? MinimumLength { get; set; }
        public int? MaximumLength { get; set; }
        public string CountryCode { get; set; }
        public string CountryFlagImageUrl { get; set; }
        public int? Order { get; set; }
        public List<AdditionalIdiResponse> InternationalDialingInformation { get; set; } = new List<AdditionalIdiResponse>();
    }

    public class AdditionalIdiResponse
    {
        public int Id { get; set; }
        public string Prefix { get; set; }
        public int MinimumLength { get; set; }
        public int MaximumLength { get; set; }
    }
}
