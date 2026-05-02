using System;
namespace ServiceTopUps.Core.Application.Infraestructure
{
	public interface IFeatureFlagService
	{
        bool CheckFlag(string flag);
        public Task<bool> IsOnline();
    }
}

