using CarbonCreditMarketplace.Services.DuyNP.Services;
using Microsoft.AspNetCore.SignalR;

namespace CarbonCreditMarketplace.Razors.DuyNP.Hubs

{
    public class CarbonCreditMarketplaceHub : Hub
    {
        private readonly ProjectDuyNpService _service;
        public CarbonCreditMarketplaceHub(ProjectDuyNpService service)
        {
            _service = service;
        }

        public async Task HubCreate_ProjectDuyNp(string ProjectDuyNpJsonString)
        {

        }
    }
}
