using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Dominio.Entidades;
using Dominio.Interfaces;

namespace Aplicacion.Servicios
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IAppLogger _logger;

        public AuthService(IUsuarioRepository usuarioRepo, IAppLogger logger)
        {
            _usuarioRepo = usuarioRepo;
            _logger = logger;
        }

        public async Task<Usuario> RegistrarAsync(RegistroDto dto)
        {
            var existente = await _usuarioRepo.GetByEmailAsync(dto.Email);
            if (existente != null) throw new InvalidOperationException("Email ya registrado");

            var user = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = Hash(dto.Password),
                Rol = string.IsNullOrEmpty(dto.Rol) ? "Usuario" : dto.Rol //aquí se define el rol
            };

            await _usuarioRepo.AddAsync(user);
            await _usuarioRepo.SaveChangesAsync();
            _logger.Info($"Usuario {user.Email} registrado con rol {user.Rol}", user.Email);
            return user;
        }


        public async Task<Usuario?> LoginAsync(LoginDto dto)
        {
            var user = await _usuarioRepo.GetByEmailAsync(dto.Email);
            if (user == null) return null;
            if (user.PasswordHash != Hash(dto.Password)) return null;
            _logger.Info($"Usuario {user.Email} inició sesión", user.Email);
            return user;
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}