using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicinesController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _medicineService.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var medicine = await _medicineService.GetByIdAsync(id);

        if (medicine == null)
        {
            return NotFound();
        }

        return Ok(medicine);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMedicineDto dto)
    {
        var id = await _medicineService.AddAsync(dto);

        return CreatedAtAction(nameof(Get), new { id }, id);
    }
}