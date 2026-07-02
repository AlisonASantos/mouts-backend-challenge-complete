using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Branches;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BranchesController : BaseController
{
    private readonly IBranchRepository _branchRepository;

    public BranchesController(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithDataList<BranchResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListBranches(CancellationToken cancellationToken)
    {
        var branches = await _branchRepository.ListAsync(cancellationToken);

        var response = branches.Select(b => new BranchResponse
        {
            Id = b.Id,
            Name = b.Name,
            Address = b.Address,
            City = b.City,
            State = b.State,
            Cnpj = b.Cnpj,
            CompanyId = b.CompanyId
        }).ToList();

        return Ok(new ApiResponseWithDataList<BranchResponse>
        {
            Success = true,
            Message = "Data query completed successfully",
            DataList = response
        });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<BranchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBranch([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var branch = await _branchRepository.GetByIdAsync(id, cancellationToken);
        if (branch == null)
            return NotFound("Branch not found");

        var response = new BranchResponse
        {
            Id = branch.Id,
            Name = branch.Name,
            Address = branch.Address,
            City = branch.City,
            State = branch.State,
            Cnpj = branch.Cnpj,
            CompanyId = branch.CompanyId
        };

        return Ok(new ApiResponseWithData<BranchResponse>
        {
            Success = true,
            Message = "Data query completed successfully",
            Data = response
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<BranchResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBranch([FromBody] CreateBranchRequest request, CancellationToken cancellationToken)
    {
        var branch = new Ambev.DeveloperEvaluation.Domain.Entities.Branch
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            State = request.State,
            Cnpj = request.Cnpj,
            CompanyId = request.CompanyId
        };

        await _branchRepository.CreateAsync(branch, cancellationToken);

        var response = new BranchResponse
        {
            Id = branch.Id,
            Name = branch.Name,
            Address = branch.Address,
            City = branch.City,
            State = branch.State,
            Cnpj = branch.Cnpj,
            CompanyId = branch.CompanyId
        };

        return Created(string.Empty, new ApiResponseWithData<BranchResponse>
        {
            Success = true,
            Message = "Branch created successfully",
            Data = response
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<BranchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBranch([FromRoute] Guid id, [FromBody] CreateBranchRequest request, CancellationToken cancellationToken)
    {
        var existing = await _branchRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            return NotFound("Branch not found");

        existing.Name = request.Name;
        existing.Address = request.Address;
        existing.City = request.City;
        existing.State = request.State;
        existing.Cnpj = request.Cnpj;
        existing.CompanyId = request.CompanyId;

        await _branchRepository.UpdateAsync(id, existing, cancellationToken);

        var response = new BranchResponse
        {
            Id = existing.Id,
            Name = existing.Name,
            Address = existing.Address,
            City = existing.City,
            State = existing.State,
            Cnpj = existing.Cnpj,
            CompanyId = existing.CompanyId
        };

        return Ok(new ApiResponseWithData<BranchResponse>
        {
            Success = true,
            Message = "Branch updated successfully",
            Data = response
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBranch([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _branchRepository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound("Branch not found");

        return Ok(new ApiResponse { Success = true, Message = "Branch deleted successfully" });
    }
}

public class CreateBranchRequest
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public Guid CompanyId { get; set; }
}

public class BranchResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public Guid CompanyId { get; set; }
}
