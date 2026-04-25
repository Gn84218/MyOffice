using Microsoft.AspNetCore.Mvc;
using MyOffice.Services;
using MyOffice.Results;
using BackendTest.DTOs;

namespace BackendTest.Controllers;

[ApiController]
[Route("api/myofficeacpd")]
public class MyOfficeAcpdController : ControllerBase
{
    private readonly MyOfficeAcpdService _service;

    public MyOfficeAcpdController(MyOfficeAcpdService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return HandleResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _service.GetByIdAsync(id);

        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMyOfficeAcpdRequest request)
    {
        var result = await _service.CreateAsync(request);

        return HandleResult(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateMyOfficeAcpdRequest request)
    {
        var result = await _service.UpdateAsync(id, request);

        return HandleResult(result);
    }


    private IActionResult HandleResult<T>(ApiResult<T> result)
    {
        if (result.StatusCode == 204)
            return NoContent();

        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _service.DeleteAsync(id);

        return HandleResult(result);
    }

}