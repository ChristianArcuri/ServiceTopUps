using System;
using System.Collections.Generic;

namespace ServiceTopUps.UnitTest.Infrastructure
{
	public static class MockDingData
	{
		public static IEnumerable<string> GetCountryIsos()
		{
			return new[] { "MX", "FS" };
		}
        public static IEnumerable<string> GetProviderCodes()
        {
            return new[] { "YDMX", "9JMX" };
        }
    }
}

