using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shared.Commom.Exceptions;
using Shared.Commom.Responses;
using UserService.Application.Commands;
using UserService.Application.Responses;
using UserService.Application.Service;
using UserService.Domain.Entities;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,HR")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;

        private readonly IMediator _mediator;

        public AuthController(IMediator mediator, ILogger<AuthController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginCommand loginCommand)
        {
            LoginResponse response = await _mediator.Send(loginCommand);
            _logger.LogInformation($"User {response.UserId} logged in!");
            return Ok(new ApiResponse<LoginResponse>
            {
                Data = response,
                Message = response.Message,
                Success = response.Success,
                StatusCode = StatusCodes.Status200OK
            });
        }

    }
}
