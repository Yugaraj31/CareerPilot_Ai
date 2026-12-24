using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface ICompanyResearchService
{
    Task<CompanyResearchDto> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<ResearchSourceDto> AddSourceAsync(Guid companyId, AddResearchSourceRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteSourceAsync(Guid companyId, Guid sourceId, CancellationToken cancellationToken = default);
    Task<CompanyResearchDto> SynthesizeAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<CompanyResearchDto> ResearchFromApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
}