using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Api.DTOs;
using Api.DTOs.Products;
using Application.Abstractions;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class BranchController : BaseApiController
    {
        private readonly IBranchRepository _repo;
        private readonly IMapper _mapper;

        public BranchController(IBranchRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET: api/branch/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<BranchDto>>> GetAll(CancellationToken ct)
        {
            var branches = await _repo.GetAllAsync(ct);
            var dto = _mapper.Map<IEnumerable<BranchDto>>(branches);
            return Ok(dto);
        }

        // GET: api/branch/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BranchDto>> GetById(int id, CancellationToken ct)
        {
            var branch = await _repo.GetByIdAsync(id, ct);
            if (branch is null) return NotFound();

            return Ok(_mapper.Map<BranchDto>(branch));
        }

        // POST: api/branch
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBranchDto body, CancellationToken ct)
        {

            var branch = _mapper.Map<Branch>(body);
            await _repo.AddAsync(branch, ct);

            var dto = _mapper.Map<BranchDto>(branch);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
    }
}
