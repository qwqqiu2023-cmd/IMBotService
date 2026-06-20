using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class CheckApiPermissionDto
    {
        public string Path { get; set; }
        public string Method { get; set; }
    }
}
