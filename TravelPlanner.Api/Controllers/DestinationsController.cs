using TravelPlanner.Business.Interfaces;
using TravelPlanner.Business.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace TravelPlanner.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DestinationsController : ControllerBase
{
    private readonly IDestinationService _destinationService;

    public DestinationsController(IDestinationService destinationService)
    {
        _destinationService = destinationService;
    }

    // GET /api/destinations
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var destinations = await _destinationService.GetAllAsync();
        return Ok(destinations);
    }

    // GET /api/destinations/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var destination = await _destinationService.GetByIdAsync(id);
        if (destination == null) return NotFound();
        return Ok(destination);
    }

    // POST /api/destinations
    [HttpPost]
    public async Task<IActionResult> Create(DestinationCreateDto dto)
    {
        var result = await _destinationService.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    // PUT /api/destinations/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, DestinationCreateDto dto)
    {
        await _destinationService.UpdateAsync(id, dto);
        return NoContent();
    }

    // DELETE /api/destinations/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _destinationService.DeleteAsync(id);
        return NoContent();
    }
}



