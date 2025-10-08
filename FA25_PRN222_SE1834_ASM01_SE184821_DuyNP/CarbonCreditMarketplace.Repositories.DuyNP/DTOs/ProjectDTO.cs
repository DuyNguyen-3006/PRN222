using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonCreditMarketplace.Repositories.DuyNP.DTOs
{
    public class ProjectDTO
    {
        public class ProjectDuyNpRequest
        {
            public string ProjectCode { get; set; }
            public string ProjectName { get; set; }
            public string Description { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public bool? Status { get; set; }
            public decimal Budget { get; set; }
        }
    }
}
