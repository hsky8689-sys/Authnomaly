using System.Net;
using Authnomaly.Domain;
using Authnomaly.Services;
using Authnomaly.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authnomaly.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Consumes("application/json")]
public class DashboardController:ControllerBase
{
    private readonly JwtService _jwtService;
    private readonly RatelimitService _ratelimitService;
    private readonly ClientApplicationsService _clientApplicationsService;
    public DashboardController(JwtService jwtService,
                               RatelimitService ratelimitService,
                               ClientApplicationsService clientApplicationsService)
    {
        _jwtService = jwtService;
        _ratelimitService = ratelimitService;
        _clientApplicationsService = clientApplicationsService;
    }
    [HttpDelete("admins/{id}")]
    [Authorize(Policy = "RequireAdmin")]
    public IActionResult DeleteAdmin([FromQuery] long id)
    {
        return new AcceptedAtActionResult("eqw","UsersController","ewq","ew");
    }
}