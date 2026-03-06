using Azure;
using ElconRiesgosApi.DTOs;
using ElconRiesgosApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ElconRiesgosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EvaluacionesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient = new HttpClient();

        public EvaluacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Evaluaciones
        [HttpGet]
        public async Task<ActionResult> GetEvaluaciones()
        {
            var evaluaciones = await (
                from e in _context.Evaluaciones
                join emp in _context.Empleados
                on e.IdEmpleado equals emp.IdEmpleado
                join dep in _context.Departamentos
                on emp.IdDepartamento equals dep.IdDepartamento into deps
                from dep in deps.DefaultIfEmpty()
                select new
                {
                    nombre = emp.Nombre,
                    departamento = dep != null ? dep.Nombre : "Sin departamento",
                    puntaje = e.Puntaje,
                    nivelRiesgo = e.NivelRiesgo,
                    fecha = e.Fecha
                }
            )
            .OrderByDescending(x => x.fecha)
            .ToListAsync();

            return Ok(evaluaciones);
        }

        // GET: api/Evaluaciones
        /*[HttpGet]
        public async Task<ActionResult> GetEvaluaciones()
        {
            var evaluaciones = await (
                from e in _context.Evaluaciones
                join emp in _context.Empleados
                on e.IdEmpleado equals emp.IdEmpleado
                select new
                {
                    nombre = emp.Nombre,
                    departamento = emp.Departamento,
                    puntaje = e.Puntaje,
                    nivelRiesgo = e.NivelRiesgo,
                    fecha = e.Fecha
                }
            ).OrderByDescending(x => x.fecha).ToListAsync();

            return Ok(evaluaciones);
        }*/

        // GET: api/Evaluaciones/5
        [HttpGet("{id}")]
            public async Task<ActionResult<Evaluacion>> GetEvaluacion(int id)
            {
                var evaluacion = await _context.Evaluaciones.FindAsync(id);

                if (evaluacion == null)
                {
                    return NotFound();
                }

                return evaluacion;
            }

        // PUT: api/Evaluaciones/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEvaluacion(int id, Evaluacion evaluacion)
        {
            if (id != evaluacion.IdEvaluacion)
            {
                return BadRequest();
            }

            _context.Entry(evaluacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EvaluacionExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Evaluaciones
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Evaluacion>> PostEvaluacion(Evaluacion evaluacion)
        {
            _context.Evaluaciones.Add(evaluacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEvaluacion", new { id = evaluacion.IdEvaluacion }, evaluacion);
        }

        // DELETE: api/Evaluaciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvaluacion(int id)
        {
            var evaluacion = await _context.Evaluaciones.FindAsync(id);
            if (evaluacion == null)
            {
                return NotFound();
            }

            _context.Evaluaciones.Remove(evaluacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EvaluacionExists(int id)
        {
            return _context.Evaluaciones.Any(e => e.IdEvaluacion == id);
        }

        [Authorize(Roles = "Empleado")]
        [HttpPost("autoevaluar")]
        public async Task<IActionResult> Autoevaluar(EvaluacionDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (empleado == null)
                return BadRequest("Empleado no encontrado");

            var json = JsonSerializer.Serialize(new
            {
                p1 = dto.Respuestas[0],
                p2 = dto.Respuestas[1],
                p3 = dto.Respuestas[2],
                p4 = dto.Respuestas[3],
                p5 = dto.Respuestas[4]
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                "http://127.0.0.1:8000/predecir", content);

            var result = await response.Content.ReadAsStringAsync();

            var iaResultado = JsonSerializer.Deserialize<IAResponse>(result);

            int puntaje = dto.Respuestas.Sum();
            string nivel = iaResultado.nivelRiesgo;
            string recomendacion = iaResultado.recomendacion;

            var evaluacion = new Evaluacion
            {
                IdEmpleado = empleado.IdEmpleado,
                Puntaje = puntaje,
                NivelRiesgo = nivel,
                Recomendacion = recomendacion
            };

            _context.Evaluaciones.Add(evaluacion);
            await _context.SaveChangesAsync();

            foreach (var r in dto.Respuestas)
            {
                var respuesta = new Respuesta
                {
                    EvaluacionId = evaluacion.IdEvaluacion,
                    NumeroPregunta = dto.Respuestas.IndexOf(r) + 1,
                    ValorRespuesta = r
                };

                _context.Respuestas.Add(respuesta);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Puntaje = puntaje,
                NivelRiesgo = nivel,
                Recomendacion = recomendacion
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("alto-riesgo")]
        public async Task<IActionResult> ObtenerAltoRiesgo()
        {
            var evaluaciones = await _context.Evaluaciones
                .Include(e => e.Empleado)
                .Where(e => e.NivelRiesgo == "Alto")
                .Select(e => new
                {
                    Empleado = e.Empleado.Nombre,
                    e.Puntaje,
                    e.NivelRiesgo,
                    e.Fecha
                })
                .ToListAsync();

            return Ok(evaluaciones);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("estadisticas")]
        public async Task<IActionResult> ObtenerEstadisticas()
        {
            var total = await _context.Evaluaciones.CountAsync();

            var bajo = await _context.Evaluaciones
                .CountAsync(e => e.NivelRiesgo == "Bajo");

            var medio = await _context.Evaluaciones
                .CountAsync(e => e.NivelRiesgo == "Medio");

            var alto = await _context.Evaluaciones
                .CountAsync(e => e.NivelRiesgo == "Alto");

            var promedio = await _context.Evaluaciones
                .AverageAsync(e => (double?)e.Puntaje) ?? 0;

            return Ok(new
            {
                TotalEvaluaciones = total,
                RiesgoBajo = bajo,
                RiesgoMedio = medio,
                RiesgoAlto = alto,
                PromedioGeneral = promedio
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("historial/{empleadoId}")]
        public async Task<IActionResult> HistorialPorEmpleado(int empleadoId)
        {
            var historial = await _context.Evaluaciones
                .Where(e => e.IdEmpleado == empleadoId)
                .Select(e => new
                {
                    e.Fecha,
                    e.Puntaje,
                    e.NivelRiesgo
                })
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            if (!historial.Any())
                return NotFound("No hay evaluaciones para este empleado");

            return Ok(historial);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("ranking-riesgo")]
        public async Task<IActionResult> RankingRiesgo()
        {
            var ranking = await _context.Evaluaciones
                .Include(e => e.Empleado)
                .GroupBy(e => new { e.Empleado.IdEmpleado, e.Empleado.Nombre })
                .Select(g => new
                {
                    Empleado = g.Key.Nombre,
                    Promedio = g.Average(e => e.Puntaje),
                    Nivel = g.Average(e => e.Puntaje) <= 10 ? "Bajo" :
                            g.Average(e => e.Puntaje) <= 20 ? "Medio" : "Alto"
                })
                .OrderByDescending(e => e.Promedio)
                .ToListAsync();

            return Ok(ranking);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("tendencia")]
        public IActionResult ObtenerTendencia(int año)
        {
            var tendencia = _context.Evaluaciones
                .Where(e => e.Fecha.Year == año)
                .GroupBy(e => new { e.Fecha.Year, e.Fecha.Month })
                .Select(g => new TendenciaDTO
                {
                    Fecha = g.Key.Year + "-" + g.Key.Month,
                    Promedio = g.Average(e => e.Puntaje)
                })
                .OrderBy(x => x.Fecha)
                .ToList();

            return Ok(tendencia);
        }

        [Authorize(Roles = "Empleado")]
        [HttpGet("mihistorial")]
        public async Task<IActionResult> MiHistorial()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (empleado == null)
                return BadRequest("Empleado no encontrado");

            var historial = await _context.Evaluaciones
                .Where(e => e.IdEmpleado == empleado.IdEmpleado)
                .Select(e => new
                {
                    e.Fecha,
                    e.Puntaje,
                    e.NivelRiesgo
                })
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            return Ok(historial);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> GenerarReportePdf()
        {
            var evaluaciones = await _context.Evaluaciones
                .Include(e => e.Empleado)
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            var total = evaluaciones.Count;
            var alto = evaluaciones.Count(e => e.NivelRiesgo == "Alto");
            var medio = evaluaciones.Count(e => e.NivelRiesgo == "Medio");
            var bajo = evaluaciones.Count(e => e.NivelRiesgo == "Bajo");
            var promedio = evaluaciones.Any() ? evaluaciones.Average(e => e.Puntaje) : 0;

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("REPORTE GENERAL DE RIESGO LABORAL")
                        .FontSize(18)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text($"Fecha de generación: {DateTime.Now:dd/MM/yyyy}");

                        col.Item().Text($"Total Evaluaciones: {total}");
                        col.Item().Text($"Riesgo Alto: {alto}");
                        col.Item().Text($"Riesgo Medio: {medio}");
                        col.Item().Text($"Riesgo Bajo: {bajo}");
                        col.Item().Text($"Promedio General: {promedio:F2}");

                        col.Item().LineHorizontal(1);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Empleado").Bold();
                                header.Cell().Text("Puntaje").Bold();
                                header.Cell().Text("Nivel").Bold();
                                header.Cell().Text("Fecha").Bold();
                            });

                            foreach (var e in evaluaciones)
                            {
                                table.Cell().Text(e.Empleado.Nombre);
                                table.Cell().Text(e.Puntaje.ToString());
                                table.Cell().Text(e.NivelRiesgo);
                                table.Cell().Text(e.Fecha.ToString("dd/MM/yyyy"));
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Sistema de Evaluación de Riesgos con IA");
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", "ReporteEvaluaciones.pdf");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("casos-criticos")]
        public async Task<IActionResult> CasosCriticos()
        {
            var total = await _context.Empleados
                .CountAsync(e => e.EsCritico);

            return Ok(total);
        }

        
        [Authorize(Roles = "Admin")]
        [HttpGet("riesgo-por-departamento")]
        public async Task<IActionResult> RiesgoPorDepartamento()
        {
            var data = await _context.Evaluaciones
                .Include(e => e.Empleado)
                .ThenInclude(e => e.Departamento)
                .GroupBy(e => e.Empleado.Departamento.Nombre)
                .Select(g => new
                {
                    Departamento = g.Key,
                    Promedio = g.Average(x => x.Puntaje)
                })
                .ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("evolucion-riesgo")]
        public async Task<IActionResult> EvolucionRiesgo()
        {
            var data = await _context.Evaluaciones
                .GroupBy(e => e.Fecha.Date)
                .Select(g => new
                {
                    Fecha = g.Key,
                    Promedio = g.Average(x => x.Puntaje)
                })
                .OrderBy(x => x.Fecha)
                .ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("porcentaje-riesgo")]
        public async Task<IActionResult> PorcentajeRiesgo()
        {
            var data = await _context.Evaluaciones
                .GroupBy(e => e.NivelRiesgo)
                .Select(g => new
                {
                    Nivel = g.Key,
                    Cantidad = g.Count()
                })
                .ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("criticos-por-departamento")]
        public async Task<IActionResult> CriticosPorDepartamento()
        {
            var data = await _context.Empleados
                .Where(e => e.EsCritico)
                .Include(e => e.Departamento)
                .GroupBy(e => e.Departamento.Nombre)
                .Select(g => new
                {
                    Departamento = g.Key,
                    Cantidad = g.Count()
                })
                .ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("evaluaciones-por-departamento")]
        public async Task<IActionResult> EvaluacionesPorDepartamento()
        {
            var data = await _context.Empleados
                .Where(e => e.IdDepartamento != null)
                .GroupBy(e => e.Departamento.Nombre)
                .Select(g => new
                {
                    departamento = g.Key,
                    cantidad = g.Count()
                })
                .ToListAsync();

            return Ok(data);
        }

        /*[Authorize(Roles = "Admin")]
        [HttpGet("criticos")]
        public async Task<IActionResult> EmpleadosCriticos()
        {
            var data = await _context.Empleados
                .Where(e => e.EsCritico == true)
                .Select(e => new
                {
                    e.Nombre,
                    Departamento = e.Departamento.Nombre
                })
                .ToListAsync();

            return Ok(data);
        }*/

        /*[Authorize(Roles = "Admin")]
        [HttpGet("criticos")]
        public async Task<IActionResult> EmpleadosCriticos()
        {
            var data = await _context.Evaluaciones
                .Where(ev => ev.Empleado.EsCritico == true)
                .Select(ev => new
                {
                    Nombre = ev.Empleado.Nombre,
                    Departamento = ev.Empleado.Departamento.Nombre,
                    Puntaje = ev.Puntaje,
                    Nivel = ev.NivelRiesgo,
                    Fecha = ev.Fecha
                })
                .OrderByDescending(ev => ev.Fecha)
                .ToListAsync();

            return Ok(data);
        }*/

        [Authorize(Roles = "Admin")]
        [HttpGet("criticos")]
        public async Task<IActionResult> EmpleadosCriticos()
        {
            var data = await _context.Empleados
                .Where(e => e.EsCritico == true)
                .Select(e => new
                {
                    Nombre = e.Nombre,
                    Departamento = e.Departamento.Nombre
                })
                .Distinct()
                .ToListAsync();

            return Ok(data);
        }






    }
}
