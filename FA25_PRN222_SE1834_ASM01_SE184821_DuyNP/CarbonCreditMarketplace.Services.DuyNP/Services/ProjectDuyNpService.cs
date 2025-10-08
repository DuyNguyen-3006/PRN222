using CarbonCreditMarketplace.Repositories.DuyNP.Entities.CarbonCreditManager.Models;
using CarbonCreditMarketplace.Repositories.DuyNP.Repositories;
using CarbonCreditMarketplace.Services.DuyNP.Interfaces;
using static CarbonCreditMarketplace.Repositories.DuyNP.DTOs.ProjectDTO;

namespace CarbonCreditMarketplace.Services.DuyNP.Services
{
        public class ProjectDuyNpService : IProjectDuyNpService
        {
            private readonly ProjectDuyNpRepository _repository;

            public ProjectDuyNpService(ProjectDuyNpRepository repository)
            {
                _repository = repository;
            }

            public async Task<int> CreateAsync(ProjectDuyNpRequest request)
            {
                if (request == null)
                    throw new ArgumentNullException(nameof(request));

                var entity = new ProjectDuyNp
                {
                    ProjectCode = request.ProjectCode,
                    ProjectName = request.ProjectName,
                    Description = request.Description,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    Status = request.Status,
                    Budget = request.Budget,
                    CreatedAt = DateTime.Now
                };

                return await _repository.CreateAsync(entity);
            }

            public async Task<bool> DeleteAsync(int id)
            {
                return await _repository.DeleteAsync(id);
            }

            public async Task<List<ProjectDuyNp>> GetAllAsyns()
            {
                return await _repository.GetAllAsyns();
            }

            public async Task<ProjectDuyNp?> GetByIdAsyns(int id)
            {
                return await _repository.GetByIdAsyns(id);
            }

        public async Task<List<ProjectDuyNp>> SearchAsyns(string ProjectCode, string ProjectName)
        {
            return await _repository.SearchAsyns(ProjectCode, ProjectName);

        }

        public async Task<int> UpdateAsync(int id, ProjectDuyNpRequest request)
        {
            var existing = await _repository.GetByIdAsyns(id);
            if (existing == null)
                throw new KeyNotFoundException($"Project with ID {id} not found.");

            existing.ProjectCode = request.ProjectCode;
            existing.ProjectName = request.ProjectName;
            existing.Description = request.Description;
            existing.StartDate = request.StartDate;
            existing.EndDate = request.EndDate;
            existing.Status = request.Status;
            existing.Budget = request.Budget;

            return await _repository.UpdateAsync(existing);
        }


    }
    }
