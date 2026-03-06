using System.ComponentModel.DataAnnotations;

namespace ElconRiesgosApi.Models
{
    public class Departamento
    {
        [Key]
        public int IdDepartamento { get; set; }

        public string Nombre { get; set; }

        public ICollection<Empleado> Empleados { get; set; }
    }
}