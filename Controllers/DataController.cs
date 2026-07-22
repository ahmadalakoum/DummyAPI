using Microsoft.AspNetCore.Mvc;
using DummyAPI.Services;

namespace DummyAPI.Controllers;

[ApiController]
[Route("api/data")]
public class DataController : ControllerBase
{
    private readonly IDataService service;


    public DataController(IDataService service)
    {
        this.service = service;
    }
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(service.GetData());
    }
}