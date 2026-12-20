using System;
using System.Collections.Generic;
using System.Text;

namespace PeerMock.BLL.DTOs.Companies
{
    public class CompanyDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
