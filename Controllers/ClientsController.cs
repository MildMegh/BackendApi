using BackendApi.Models;
using BackendApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly ClientService _service;

    public ClientsController(ClientService service)
    {
        _service = service;
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var clients = await _service.GetAllAsync();
            return Ok(clients);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetAll Error: {ex}");
            return StatusCode(500, "Internal server error");
        }
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        try
        {
            var client = await _service.GetByIdAsync(id);

            if (client == null)
                return NotFound($"Client with id {id} not found");

            return Ok(client);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetById Error: {ex}");
            return StatusCode(500, "Internal server error");
        }
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(Client client)
    {
        try
        {
            var created = await _service.CreateAsync(client);

            if (created == null)
                return BadRequest("Failed to create client");

            return Ok(created);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Create Error: {ex}");
            return StatusCode(500, "Internal server error");
        }
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Client client)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, client);

            if (!updated)
                return NotFound($"Client with id {id} not found");

            return Ok("Updated successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Update Error: {ex}");
            return StatusCode(500, "Internal server error");
        }
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound($"Client with id {id} not found");

            return Ok("Deleted successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Delete Error: {ex}");
            return StatusCode(500, "Internal server error");
        }
    }
}