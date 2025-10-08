using CarbonCreditMarketplace.Repositories.DuyNP.Entities.CarbonCreditManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonCreditMarketplace.Repositories.DuyNP.Entities
{
    public class TaskDuyNp
    {
        public int TaskId { get; set; }

        public int ProjectId { get; set; }

        public string TaskName { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool?  Status { get; set; }

        public decimal TargetCO2Kg { get; set; }

        public string AssignedTo { get; set; }

        public DateTime CreatedAt { get; set; }

        public ProjectDuyNp Project { get; set; }
    }
}
