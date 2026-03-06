using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ElconRiesgosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IAController : ControllerBase
    {

        [Authorize(Roles = "Admin")]
        [HttpPost("reentrenar")]
        public IActionResult ReentrenarModelo()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = "train_model.py",
                    WorkingDirectory = @"C:\Users\ADMIN\OneDrive - UNIANDES\Escritorio\IA_Riesgo",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(psi))
                {
                    process.WaitForExit();

                    var output = process.StandardOutput.ReadToEnd();
                    var error = process.StandardError.ReadToEnd();

                    if (process.ExitCode != 0)
                    {
                        return BadRequest(new
                        {
                            mensaje = "Error al reentrenar modelo",
                            detalle = error
                        });
                    }

                    return Ok(new
                    {
                        mensaje = "Modelo reentrenado correctamente",
                        log = output
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = "Error ejecutando Python",
                    detalle = ex.Message
                });
            }
        }
    }
}