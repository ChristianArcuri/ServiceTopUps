#nullable disable
namespace ServiceTopUps.Core.Entities.TopUps.Base;

public partial class AdditionalIdi
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Prefix { get; set; }
    public int IdiminimumLength { get; set; }
    public int IdimaximumLength { get; set; }
    public bool? Deleted { get; set; }
}