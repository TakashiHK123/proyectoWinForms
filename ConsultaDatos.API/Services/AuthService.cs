using System;
using System.Security.Cryptography;
using System.Text;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Services
{
    public interface IAuthService
    {
        LoginResponse? Login(LoginRequest request);
        Usuario? Register(RegisterRequest request);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }

    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IJwtService _jwtService;

        public AuthService(IUsuarioRepository usuarioRepository, IJwtService jwtService)
        {
            _usuarioRepository = usuarioRepository;
            _jwtService = jwtService;
        }

        public LoginResponse? Login(LoginRequest request)
        {
            var usuario = _usuarioRepository.ObtenerPorUsername(request.Username);
            
            if (usuario == null || !VerifyPassword(request.Password, usuario.PasswordHash))
            {
                return null;
            }

            var token = _jwtService.GenerarToken(usuario);
            
            return new LoginResponse
            {
                Token = token,
                Username = usuario.Username,
                Rol = usuario.Rol,
                Expiracion = DateTime.UtcNow.AddHours(1)
            };
        }

        public Usuario? Register(RegisterRequest request)
        {
            var usuarioExistente = _usuarioRepository.ObtenerPorUsername(request.Username);
            
            if (usuarioExistente != null)
            {
                throw new InvalidOperationException("El usuario ya existe");
            }

            var usuario = new Usuario
            {
                Username = request.Username,
                PasswordHash = HashPassword(request.Password),
                Rol = request.Rol,
                FechaCreacion = DateTime.UtcNow
            };

            return _usuarioRepository.Crear(usuario);
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public bool VerifyPassword(string password, string hash)
        {
            var passwordHash = HashPassword(password);
            return passwordHash == hash;
        }
    }
}
