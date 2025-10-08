using CarbonCreditMarketplace.Repositories.DuyNP.Entities.CarbonCreditManager.Models;
using CarbonCreditMarketplace.Services.DuyNP.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Hosting;

namespace CarbonCreditMarketplace.Razors.DuyNP.Pages.Project
{
    public class IndexModel : PageModel
    {
        private const int PageSize = 10;
        private readonly IProjectDuyNpService _service;

        public IndexModel(IProjectDuyNpService service)
        {
            _service = service;
        }

        public IList<ProjectDuyNp> ProjectList { get; set; } = default!;
        // Pagination properties
        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public int TotalPages { get; set; }

        [BindProperty(SupportsGet = true)]
        public string ProjectName { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string ProjectCode { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            var allItems = await _service.SearchAsyns(ProjectName, ProjectCode);

            TotalPages = (int)Math.Ceiling(allItems.Count / (double)PageSize);

            // Lấy dữ liệu cho trang hiện tại
            ProjectList = allItems
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
    }
}
