using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SalesController(
        ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _saleService.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSaleDto dto)
    {
        var id = await _saleService.RecordSaleAsync(dto);

        return Ok(id);
    }
}