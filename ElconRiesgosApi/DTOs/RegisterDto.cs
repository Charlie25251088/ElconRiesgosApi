namespace ElconRiesgosApi.DTOs
{
    public class RegisterDto
    {

        public string Email { get; set; }
        public string Password { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; } // Admin o Empleado
    }
}
