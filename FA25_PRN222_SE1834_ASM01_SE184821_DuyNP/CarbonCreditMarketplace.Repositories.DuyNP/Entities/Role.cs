using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonCreditMarketplace.Repositories.DuyNP.Entities
{
    public partial class Role
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public virtual ICollection<UserDuyNp> UsersDuyNps { get; set; } = new List<UserDuyNp>();
    }
}
