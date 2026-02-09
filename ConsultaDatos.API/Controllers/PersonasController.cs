using System;
using System.Collections.Generic;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaDatos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requiere autenticación para todos los endpoints
    public class PersonasController : ControllerBase
    {
        private readonly IPersonaService _personaService;

        public PersonasController(IPersonaService personaService)
        {
            _personaService = personaService;
        }

        [HttpGet("{ci}")]
        public ActionResult<Persona> ObtenerPorCI(string ci)
        {
            try
            {
                var persona = _personaService.ConsultarPorCI(ci);
                if (persona == null)
                    return NotFound(new { mensaje = "Persona no encontrada" });

                return Ok(persona);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult<Persona> Crear([FromBody] PersonaDto personaDto)
        {
            try
            {
                var persona = _personaService.CrearPersona(personaDto);
                return CreatedAtAction(nameof(ObtenerPorCI), new { ci = persona.CI }, persona);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{ci}")]
        public ActionResult<Persona> Actualizar(string ci, [FromBody] PersonaDto personaDto)
        {
            try
            {
                var persona = _personaService.ActualizarPersona(ci, personaDto);
                if (persona == null)
                    return NotFound(new { mensaje = "Persona no encontrada" });

                return Ok(persona);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult<IEnumerable<Persona>> ObtenerTodas()
        {
            try
            {
                var personas = _personaService.ObtenerTodas();
                return Ok(personas);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
