/*using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElconRiesgosApi.Models
{
    public class Empleado
    {
        [Key]
        public int IdEmpleado { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Cedula { get; set; }

        public string Cargo { get; set; }

        // 🔴 RELACIÓN CON EL USUARIO LOGIN
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        [System.Text.Json.Serialization.JsonIgnore]
        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }

        public bool EsCritico { get; set; } = false;

        public int? IdDepartamento { get; set; }

        public Departamento Departamento { get; set; }
    }
}*/

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElconRiesgosApi.Models
{
    public class Empleado
    {
        [Key]
        public int IdEmpleado { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Cedula { get; set; }

        public string Cargo { get; set; }

        // 🔴 RELACIÓN CON EL USUARIO LOGIN
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        [System.Text.Json.Serialization.JsonIgnore]
        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }

        // 🔴 MARCA SI ES CRÍTICO
        public bool EsCritico { get; set; } = false;

        // 🔴 FOREIGN KEY DEL DEPARTAMENTO
        public int? IdDepartamento { get; set; }

        [ForeignKey("IdDepartamento")]
        public Departamento? Departamento { get; set; }
    }
}