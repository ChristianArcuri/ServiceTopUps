using ServiceTopUps.Core.Entities.TopUps.Base;

namespace ServiceTopUps.Core.Entities.TopUps
{
    public class CountryWithAdditionalIdi : Country
    {
        public List<AdditionalIdiDto> AdditionalIdi { get; set; } = new List<AdditionalIdiDto>();
    }

    public partial class AdditionalIdiDto
    {
        public int AdditionalIdiId { get; set; }
        public string AdditionalIdiPrefix { get; set; } = string.Empty;
        public int AdditionalIdiMaxLength { get; set; }
        public int AdditionalIdiMinLength { get; set; }
    }
}
