using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ElconRiesgosApi.Models
{
    public class Evaluacion
    {
        [Key]
        public int IdEvaluacion { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int IdEmpleado { get; set; }

        [ForeignKey("IdEmpleado")]
        [JsonIgnore]
        [ValidateNever]
        public Empleado Empleado { get; set; }

        public int Pregunta1 { get; set; }
        public int Pregunta2 { get; set; }
        public int Pregunta3 { get; set; }
        public int Pregunta4 { get; set; }
        public int Pregunta5 { get; set; }

        public string NivelRiesgo { get; set; }
        public int Puntaje { get; set; }
        public string Recomendacion { get; set; }
    }
}