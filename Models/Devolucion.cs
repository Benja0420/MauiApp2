using System;

namespace MauiApp2.Models
{
    public class Devolucion
    {
        public int DevolucionID { get; set; }
        public int VentaID { get; set; }
        public int ClienteID { get; set; }
        public int ProductoID { get; set; }
        public DateTime FechaDevolucion { get; set; } = DateTime.Now;
        public int Cantidad { get; set; }
        public string Motivo { get; set; }
        public string TipoCompensacion { get; set; }
        public decimal Monto { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }
}
