using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Companies;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CompaniesController : BaseController
{
    private readonly ICompanyRepository _companyRepository;

    public CompaniesController(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithDataList<CompanyResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCompanies(CancellationToken cancellationToken)
    {
        var companies = await _companyRepository.ListAsync(cancellationToken);

        var response = companies.Select(c => new CompanyResponse
        {
            Id = c.Id,
            Name = c.Name,
            Cnpj = c.Cnpj,
            SocialReason = c.SocialReason
        }).ToList();

        return Ok(new ApiResponseWithDataList<CompanyResponse>
        {
            Success = true,
            Message = "Data query completed successfully",
            DataList = response
        });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<CompanyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCompany([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var company = await _companyRepository.GetByIdAsync(id, cancellationToken);
        if (company == null)
            return NotFound("Company not found");

        var response = new CompanyResponse
        {
            Id = company.Id,
            Name = company.Name,
            Cnpj = company.Cnpj,
            SocialReason = company.SocialReason
        };

        return Ok(new ApiResponseWithData<CompanyResponse>
        {
            Success = true,
            Message = "Data query completed successfully",
            Data = response
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CompanyResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyRequest request, CancellationToken cancellationToken)
    {
        var company = new Ambev.DeveloperEvaluation.Domain.Entities.Company
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Cnpj = request.Cnpj,
            SocialReason = request.SocialReason
        };

        await _companyRepository.CreateAsync(company, cancellationToken);

        var response = new CompanyResponse
        {
            Id = company.Id,
            Name = company.Name,
            Cnpj = company.Cnpj,
            SocialReason = company.SocialReason
        };

        return Created(string.Empty, new ApiResponseWithData<CompanyResponse>
        {
            Success = true,
            Message = "Company created successfully",
            Data = response
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<CompanyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCompany([FromRoute] Guid id, [FromBody] CreateCompanyRequest request, CancellationToken cancellationToken)
    {
        var existing = await _companyRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            return NotFound("Company not found");

        existing.Name = request.Name;
        existing.Cnpj = request.Cnpj;
        existing.SocialReason = request.SocialReason;

        await _companyRepository.UpdateAsync(id, existing, cancellationToken);

        var response = new CompanyResponse
        {
            Id = existing.Id,
            Name = existing.Name,
            Cnpj = existing.Cnpj,
            SocialReason = existing.SocialReason
        };

        return Ok(new ApiResponseWithData<CompanyResponse>
        {
            Success = true,
            Message = "Company updated successfully",
            Data = response
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCompany([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _companyRepository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound("Company not found");

        return Ok(new ApiResponse { Success = true, Message = "Company deleted successfully" });
    }
}

public class CreateCompanyRequest
{
    public string Name { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string SocialReason { get; set; } = string.Empty;
}

public class CompanyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string SocialReason { get; set; } = string.Empty;
}
