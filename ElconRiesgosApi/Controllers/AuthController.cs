using ElconRiesgosApi.DTOs;
using ElconRiesgosApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
//using ElconRiesgosApi.Models;

namespace ElconRiesgosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _context = context;
        }

        // 🔹 REGISTRO
        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return BadRequest("El usuario ya existe.");



            ApplicationUser user = new ApplicationUser()
            {
                Email = model.Email,
                UserName = model.Email,
                NombreCompleto = model.NombreCompleto
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Crear rol si no existe
            if (!await _roleManager.RoleExistsAsync(model.Rol))
                await _roleManager.CreateAsync(new IdentityRole(model.Rol));

            await _userManager.AddToRoleAsync(user, model.Rol);

            // 🔥 SI ES EMPLEADO, CREAR REGISTRO AUTOMÁTICO
            if (model.Rol == "Empleado")
            {
                var empleado = new Empleado
                {
                    Nombre = model.NombreCompleto,
                    Cedula = "0000000000", // puedes luego editar
                    Cargo = "Sin asignar",
                    ApplicationUserId = user.Id
                };

                _context.Empleados.Add(empleado);
                await _context.SaveChangesAsync();
            }

            //return Ok("Usuario registrado correctamente.");

            return Ok(new
            {
                mensaje = "Usuario registrado correctamente"
            });
        }

        // 🔹 LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized("Credenciales inválidas.");

            var validPassword = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!validPassword)
                return Unauthorized("Credenciales inválidas.");

            var userRoles = await _userManager.GetRolesAsync(user);

            /*var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };*/

            var authClaims = new List<Claim>
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id),   // 🔥 ESTE ES EL MÁS IMPORTANTE
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])),
                claims: authClaims,
                signingCredentials: new SigningCredentials(
                    authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo
            });


        }

        [Authorize(Roles = "Admin")]
        [HttpGet("usuarios")]
        public async Task<IActionResult> GetUsuarios()
        {
            var usuarios = _userManager.Users.ToList();

            var resultado = new List<object>();

            foreach (var user in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(user);

                resultado.Add(new
                {
                    user.Id,
                    user.NombreCompleto,
                    user.Email,
                    Rol = roles.FirstOrDefault()
                });
            }

            return Ok(resultado);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarUsuario(string id, RegisterDto model)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound("Usuario no encontrado");

            user.NombreCompleto = model.NombreCompleto;
            user.Email = model.Email;
            user.UserName = model.Email;

            await _userManager.UpdateAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, roles);
            await _userManager.AddToRoleAsync(user, model.Rol);

            return Ok(new { mensaje = "Usuario actualizado correctamente" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("eliminar/{id}")]
        public async Task<IActionResult> EliminarUsuario(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound("Usuario no encontrado");

            // Eliminar empleado vinculado
            var empleado = _context.Empleados
                .FirstOrDefault(e => e.ApplicationUserId == id);

            if (empleado != null)
                _context.Empleados.Remove(empleado);

            await _context.SaveChangesAsync();

            await _userManager.DeleteAsync(user);

            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }

    }
}