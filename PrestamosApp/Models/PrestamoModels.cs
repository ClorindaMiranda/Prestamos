using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace PrestamosApp.Models
{
    public class PrestamoModels
    {
    }

    public class Cliente
    {
        [PrimaryKey, AutoIncrement] // <-- Esto es lo que le faltaba a Cliente
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }

    public class Prestamo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal MontoPrestado { get; set; }     // Ej: 109500
        public decimal PorcentajeInteres { get; set; } = 60m; // Valor por defecto
        public int PlazoMeses { get; set; }            // Ej: 6 meses
        public decimal MontoInteres { get; set; }      // Ej: 65700
        public decimal TotalAPagar { get; set; }       // Ej: 175200
        public decimal CuotaSemanalSugerida { get; set; } // Ej: 7300
        public DateTime FechaInicio { get; set; }
        public DateTime FechaVencimiento { get; set; }
    }

    public class Abono
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int PrestamoId { get; set; }
        public decimal MontoAbonado { get; set; }      // Ejemplo: 7300, 5000, etc.
        public DateTime FechaAbono { get; set; }
        public decimal SaldoRestante { get; set; }     // El saldo que va bajando línea a línea
    }
}
