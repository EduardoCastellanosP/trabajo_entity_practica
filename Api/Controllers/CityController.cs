using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Api.DTOs.Products;
using Application.Abstractions;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityController : ControllerBase
    {
        private readonly ICityRepository _repo;
        private readonly IMapper _mapper;

        public CityController(ICityRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCityDto body, CancellationToken ct)
        {
            // 👇 Aquí va esa línea: convierte el DTO en una entidad
            var city = _mapper.Map<City>(body);

            // Guarda la entidad en la base de datos
            await _repo.AddAsync(city, ct);

            // Convierte la entidad de nuevo en DTO para devolverla
            var dto = _mapper.Map<CityDto>(city);

            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CityDto>> GetById(int id, CancellationToken ct)
        {
            var city = await _repo.GetByIdAsync(id, ct);
            if (city is null) return NotFound();

            return Ok(_mapper.Map<CityDto>(city));
        }
    }
}
