using CarbonCreditMarketplace.Repositories.DuyNP.Entities.CarbonCreditManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CarbonCreditMarketplace.Repositories.DuyNP.DTOs.ProjectDTO;

namespace CarbonCreditMarketplace.Services.DuyNP.Interfaces
{
    public interface IProjectDuyNpService
    {
        Task<int> CreateAsync(ProjectDuyNpRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<ProjectDuyNp>> GetAllAsyns();
        Task<ProjectDuyNp?> GetByIdAsyns(int id);
        Task<int> UpdateAsync(int id, ProjectDuyNpRequest request);
        Task<List<ProjectDuyNp>> SearchAsyns(string ProjectCode, string ProjectName);
    }
}
