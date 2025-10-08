
namespace CarbonCreditMarketplace.Repositories.DuyNP.Entities
{
    using System;

    namespace CarbonCreditManager.Models
    {
        public class ProjectDuyNp
        {
            public int ProjectDuyNPId { get; set; }

            public string ProjectCode { get; set; }

            public string ProjectName { get; set; }

            public string Description { get; set; }

            public DateTime StartDate { get; set; }

            public DateTime? EndDate { get; set; }

            public bool? Status { get; set; }

            public decimal Budget { get; set; }

            public string CreatedBy { get; set; }

            public DateTime CreatedAt { get; set; }

            public ICollection<TaskDuyNp> Tasks { get; set; }

        }
    }

}
