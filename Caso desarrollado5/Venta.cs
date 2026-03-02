using System;
using System.Collections.Generic;
using System.Text;

namespace Caso_desarrollado5
{
    public class Venta
    {
        // Propiedades públicas (según el diagrama UML del PDF)
        public string cliente { get; set; }
        public string ruc { get; set; }
        public DateTime fecha { get; set; }
        public DateTime hora { get; set; }
        public string producto { get; set; }
        public int cantidad { get; set; }

        // Método asignaPrecio (tabla de precios del PDF)
        public double asignaPrecio()
        {
            switch (producto)
            {
                case "Lavadora": return 1500.00;
                case "Refrigeradora": return 3500.00;
                case "Licuadora": return 500.00;
                case "Extractora": return 150.00;
                case "Radiograbadora": return 750.00;
                case "DVD": return 100.00;
                case "Blu Ray": return 250.00;
                default: return 0;
            }
        }

        // Método calculaSubtotal (precio x cantidad)
        public double calculaSubtotal()
        {
            return asignaPrecio() * cantidad;
        }
    }
}
    