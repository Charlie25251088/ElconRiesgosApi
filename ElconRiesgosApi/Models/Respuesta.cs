using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElconRiesgosApi.Models
{
    public class Respuesta
    {
        [Key]
        public int IdRespuesta { get; set; }

        public int EvaluacionId { get; set; }

        public int NumeroPregunta { get; set; }

        public int ValorRespuesta { get; set; }

        [ForeignKey("EvaluacionId")]
        public Evaluacion Evaluacion { get; set; }
    }
}