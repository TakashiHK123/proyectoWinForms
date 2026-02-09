using System;
using ConsultaDatos.API.Models;
using ConsultaDatos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaDatos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = _authService.Login(request);
                
                if (response == null)
                {
                    return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("register")]
        public ActionResult<Usuario> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var usuario = _authService.Register(request);
                return CreatedAtAction(nameof(Register), new { id = usuario.Id }, new 
                { 
                    id = usuario.Id,
                    username = usuario.Username,
                    rol = usuario.Rol
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
