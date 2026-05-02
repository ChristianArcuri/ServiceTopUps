using System;
namespace ServiceTopUps.Core.Entities.TopUps
{
	public class SettingDefinitionDto
	{
        public int SettingDefinitionId { get; set; }
		public string SettingDefinitionName { get; set; }
        public string SettingDefinitionDescription { get; set; }
        public bool SettingDefinitionMandatory{ get; set; }
    }
}