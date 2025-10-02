using Api.DTOs.Products;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : BaseApiController
    {
        private readonly ICompanyRepository _repo;
        private readonly IMapper _mapper;

        public CompanyController(ICompanyRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // ✅ Obtener todas las compañías
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetAll(CancellationToken ct)
        {
            var companies = await _repo.GetAllAsync(ct);
            var dto = _mapper.Map<IEnumerable<CompanyDto>>(companies);
            return Ok(dto);
        }

        // ✅ Obtener compañía por ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CompanyDto>> GetById(int id, CancellationToken ct)
        {
            var company = await _repo.GetByIdAsync(id, ct);
            if (company is null) return NotFound();

            return Ok(_mapper.Map<CompanyDto>(company));
        }

        // ✅ Crear nueva compañía
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCompanyDto body, CancellationToken ct)
        {
        

            var company = _mapper.Map<Company>(body);
            await _repo.AddAsync(company, ct);

            var dto = _mapper.Map<CompanyDto>(company);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
    }
}
