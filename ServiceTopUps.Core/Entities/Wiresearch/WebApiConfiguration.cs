using System;
namespace ServiceTopUps.Core.Entities.Wiresearch
{
    public partial class WebApiConfiguration
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public int LanguageId { get; set; }
        public bool IsActive { get; set; }
        public string Key { get; set; }
        public string Description { get; set; }
    }
}

