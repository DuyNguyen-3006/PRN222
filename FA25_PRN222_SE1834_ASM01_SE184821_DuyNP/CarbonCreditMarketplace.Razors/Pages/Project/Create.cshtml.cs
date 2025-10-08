using CarbonCreditMarketplace.Services.DuyNP.Interfaces;
using CarbonCreditMarketplace.Services.DuyNP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static CarbonCreditMarketplace.Repositories.DuyNP.DTOs.ProjectDTO;

namespace CarbonCreditMarketplace.Razors.DuyNP.Pages.Project
{
    public class CreateModel : PageModel
    {
        private readonly IProjectDuyNpService _projectDuyNpService;
        private readonly ProjectDuyNpService _service;

        public CreateModel(IProjectDuyNpService projectDuyNpService, ProjectDuyNpService service)
        {
            _projectDuyNpService = projectDuyNpService;
            _service = service;
        }

        [BindProperty]
        public ProjectDuyNpRequest ProjectDuyNp { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _service.CreateAsync(ProjectDuyNp);
                TempData["SuccessMessage"] = "? Project created successfully!";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"? Error: {ex.Message}");
                return Page();
            }
        }
    }
}
