using CarbonCreditMarketplace.Repositories.DuyNP.Data;
using CarbonCreditMarketplace.Repositories.DuyNP.Entities;
using CarbonCreditMarketplace.Repositories.DuyNP.Implementation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonCreditMarketplace.Repositories.DuyNP.Repositories
{
    public class UserRepository : GenericRepository<UserRepository>
    {
        public UserRepository() { }
        public UserRepository(FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContext context) => _context = context;
        public async Task<UserDuyNp> GetUserAccount(string userName, string password)
        {
            return await _context.UserDuyNps
                  .FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password && u.IsActive == true);

            //return await _context.UserDuyNps.FirstOrDefaultAsync(u => u.Phone == userName && u.Password == password && u.IsActive == true);

            //return await _context.UserDuyNps.FirstOrDefaultAsync(u => u.EmployeeCode == userName && u.Password == password && u.IsActive == true);

            //return await _context.UserDuyNps.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password && u.IsActive == true);
        }
    }
}
