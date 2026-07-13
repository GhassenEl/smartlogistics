using Microsoft.AspNetCore.Mvc;
using SmartLogistics.Api.Models;
using SmartLogistics.Api.Services;

namespace SmartLogistics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(LogisticsService logistics) : ControllerBase
{
    [HttpGet]
    public ActionResult<DashboardKpis> Get() => Ok(logistics.GetKpis());
}

[ApiController]
[Route("api/[controller]")]
public class VehiclesController(LogisticsService logistics) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(logistics.GetVehicles());
}

[ApiController]
[Route("api/[controller]")]
public class DriversController(LogisticsService logistics) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(logistics.GetDrivers());
}

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController(LogisticsService logistics) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(logistics.GetShipments());

    [HttpPost]
    public ActionResult<Shipment> Create([FromBody] CreateShipmentRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Client) || string.IsNullOrWhiteSpace(req.Destination))
            return BadRequest(new { error = "Client et destination requis." });
        return Ok(logistics.CreateShipment(req));
    }
}

[ApiController]
[Route("api/[controller]")]
public class RoutesController(LogisticsService logistics) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(logistics.GetRoutes());

    [HttpPost("optimize")]
    public IActionResult Optimize([FromBody] OptimizeRoutesRequest? req)
        => Ok(logistics.OptimizeRoutes(req ?? new OptimizeRoutesRequest(null)));
}
