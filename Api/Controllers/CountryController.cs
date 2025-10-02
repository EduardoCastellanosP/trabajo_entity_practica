using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Api.DTOs.Products;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly ICountryRepository _repo;
        private readonly IMapper _mapper;

        public CountryController(ICountryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // ✅ Obtener todos los países
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetAll(CancellationToken ct)
        {
            var countries = await _repo.GetAllAsync(ct);
            var dto = _mapper.Map<IEnumerable<CountryDto>>(countries);
            return Ok(dto);
        }

        // ✅ Obtener país por Id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CountryDto>> GetById(int id, CancellationToken ct)
        {
            var country = await _repo.GetByIdAsync(id, ct);
            if (country is null) return NotFound();

            var dto = _mapper.Map<CountryDto>(country);
            return Ok(dto);
        }

        // ✅ Crear país
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCountryDto body, CancellationToken ct)
        {
            var country = _mapper.Map<Country>(body);
            await _repo.AddAsync(country, ct);

            var dto = _mapper.Map<CountryDto>(country);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
    }
}
