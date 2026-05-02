using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.Models
{
    public class DingResponse
    {
        public int ResultCode { get; set; }
        public List<ErrorCode> ErrorCodes { get; set; }
    }
}
