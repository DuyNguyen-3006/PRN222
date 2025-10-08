using CarbonCreditMarketplace.Repositories.DuyNP.Data;
using CarbonCreditMarketplace.Repositories.DuyNP.Entities;
using CarbonCreditMarketplace.Repositories.DuyNP.Entities.CarbonCreditManager.Models;
using CarbonCreditMarketplace.Repositories.DuyNP.Implementation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarbonCreditMarketplace.Repositories.DuyNP.Repositories
{
    public class ProjectDuyNpRepository : GenericRepository<ProjectDuyNp>
    {
        private readonly FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContext _context;

        public ProjectDuyNpRepository()
        {
            _context = new FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContext();
        }

        public ProjectDuyNpRepository(FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContext context)
        {
            _context = context ?? new FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContext();
        }


        public async Task<int> CreateAsync(ProjectDuyNp project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            await _context.Projects.AddAsync(project);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProjectDuyNp>> GetAllAsyns()
        {
            return await _context.Projects.AsNoTracking().ToListAsync();
        }

        public async Task<ProjectDuyNp?> GetByIdAsyns(int id)
        {
            return await _context.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectDuyNPId == id);
        }

        public async Task<int> UpdateAsync(ProjectDuyNp request)
        {
            var existing = await _context.Projects.FindAsync(request.ProjectDuyNPId);
            if (existing == null)
                throw new KeyNotFoundException($"Project with ID {request.ProjectDuyNPId} not found.");

            existing.ProjectCode = request.ProjectCode;
            existing.ProjectName = request.ProjectName;
            existing.Description = request.Description;
            existing.StartDate = request.StartDate;
            existing.EndDate = request.EndDate;
            existing.Status = request.Status;
            existing.Budget = request.Budget;

            _context.Projects.Update(existing);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<ProjectDuyNp>> SearchAsyns(string projectCode, string projectName)
        {
            var query = _context.Projects.AsQueryable();

            if (!string.IsNullOrWhiteSpace(projectCode))
                query = query.Where(p => p.ProjectCode.Contains(projectCode));

            if (!string.IsNullOrWhiteSpace(projectName))
                query = query.Where(p => p.ProjectName.Contains(projectName));

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }
    }
}
