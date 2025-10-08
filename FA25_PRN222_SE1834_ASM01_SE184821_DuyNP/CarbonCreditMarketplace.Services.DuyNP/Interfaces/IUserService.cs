using CarbonCreditMarketplace.Repositories.DuyNP.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonCreditMarketplace.Services.DuyNP.Interfaces
{
    public interface IUserService
    {
        Task<UserDuyNp> GetUserAccount(string username, string password);
    }
}
