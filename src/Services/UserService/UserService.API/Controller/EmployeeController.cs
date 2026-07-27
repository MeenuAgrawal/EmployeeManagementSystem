using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Commom.Responses;
using UserService.Application;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IMediator mediator, ILogger<EmployeeController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost]
        //[AllowAnonymous]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUser(CreateEmployeeCommand createEmployeeCommand)
        {
            var userId = await _mediator.Send(createEmployeeCommand);
            _logger.LogInformation("Employee is created!, Employee: {userId}", userId);
            return Ok(new ApiResponse<Guid>
            {
                Data = userId,
                Message = "Employee is created!",
                Success = true,
                StatusCode = StatusCodes.Status200OK
            });
        }
        

    }
}
