using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities.TopUps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.Response
{
    public class ProvidersQueryResponse
    {
       public IEnumerable<Provider> Providers { get; set; }
    }
}
