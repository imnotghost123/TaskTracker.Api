using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.Services.Authetication.Commands;

namespace TaskTracker.Api.Controllers
{
    [Route("api/auth")]
    public class AuthController : MediatRController
    {
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login(LoginCommand command, CancellationToken ct)
        {
            var token = await Mediator.Send(command, ct);
            if (string.IsNullOrEmpty(token)) return Unauthorized();

            Response.Cookies.Append("access_token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

            return Ok(new { accessToken = token });
        }

        //[Authorize]
        //[HttpPost("logout")]
        //public async Task<IActionResult> Logout(CancellationToken ct)
        //{
        //    await Mediator.Send(new LogoutCommand(User.FindFirst("sub")!.Value), ct);
        //    return NoContent();
        //}
    }
}
