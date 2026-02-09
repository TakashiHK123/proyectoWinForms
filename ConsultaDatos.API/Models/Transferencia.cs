using System;

namespace ConsultaDatos.API.Models
{
    public class Transferencia
    {
        public int Id { get; set; }
        public string CIOrigen { get; set; } = string.Empty;
        public string CIDestino { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Concepto { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }

    public class TransferenciaDto
    {
        public string CIOrigen { get; set; } = string.Empty;
        public string CIDestino { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public string Concepto { get; set; } = string.Empty;
    }
}
