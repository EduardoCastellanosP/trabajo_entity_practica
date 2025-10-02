using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Api.DTOs;          
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Api.DTOs.Products;
using Application.Abstractions;
using Domain.Entities;

namespace Api.Controllers
{
    public class RegionController : BaseApiController
    {
        private readonly IRegionRepository _repo;
        private readonly IMapper _mapper;

        public RegionController(IRegionRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET: api/region/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<RegionDto>>> GetAll(CancellationToken ct)
        {
            var regions = await _repo.GetAllAsync(ct);
            var dto = _mapper.Map<IEnumerable<RegionDto>>(regions);
            return Ok(dto);
        }

        // GET: api/region/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RegionDto>> GetById(int id, CancellationToken ct)
        {
            var region = await _repo.GetByIdAsync(id, ct);
            if (region is null) return NotFound();

            return Ok(_mapper.Map<RegionDto>(region));
        }

        // POST: api/region
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRegionDto body, CancellationToken ct)
        {
           

            var region = _mapper.Map<Region>(body);
            await _repo.AddAsync(region, ct);

            var dto = _mapper.Map<RegionDto>(region);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
    }
}
