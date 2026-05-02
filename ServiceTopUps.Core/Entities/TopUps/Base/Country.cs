#nullable disable
namespace ServiceTopUps.Core.Entities.TopUps.Base;

public partial class Country
{
    public int Id { get; set; }
    public int SuplierProviderId { get; set; }
    public int? CountryStandardId { get; set; }
    public string Iso { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int? IdiminimumLength { get; set; }
    public int? IdimaximumLength { get; set; }
    public string IdicountryCode { get; set; }
    public string CountryFlagImageUrl { get; set; }
    public int? Order { get; set; }
    public bool? Enabled { get; set; }
    public bool? Deleted { get; set; }
}