using CarbonCreditMarketplace.Repositories.DuyNP.Entities;
using CarbonCreditMarketplace.Repositories.DuyNP.Repositories;
using CarbonCreditMarketplace.Services.DuyNP.Interfaces;
namespace CarbonCreditMarketplace.Services.DuyNP.Services
{
    public class UserService
    {
        private readonly UserRepository _repository;
        public UserService() => _repository = new UserRepository();

        public async Task<UserDuyNp> GetUserAccount(string username, string password)
        {
            try
            {
                return await _repository.GetUserAccount(username, password);
            }
            catch (Exception ex) { }

            return null;
        }
    }
}
