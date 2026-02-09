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
    public class TransferenciasController : ControllerBase
    {
        private readonly ITransferenciaService _transferenciaService;

        public TransferenciasController(ITransferenciaService transferenciaService)
        {
            _transferenciaService = transferenciaService;
        }

        [HttpPost]
        public ActionResult<Transferencia> Crear([FromBody] TransferenciaDto transferenciaDto)
        {
            try
            {
                var transferencia = _transferenciaService.RealizarTransferencia(transferenciaDto);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = transferencia.Id }, transferencia);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Transferencia> ObtenerPorId(int id)
        {
            try
            {
                var transferencia = _transferenciaService.ObtenerPorId(id);
                if (transferencia == null)
                    return NotFound(new { mensaje = "Transferencia no encontrada" });

                return Ok(transferencia);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("persona/{ci}")]
        public ActionResult<IEnumerable<Transferencia>> ObtenerPorPersona(string ci)
        {
            try
            {
                var transferencias = _transferenciaService.ObtenerPorPersona(ci);
                return Ok(transferencias);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
