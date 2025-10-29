using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace automotores.BACK
{
    public class Auto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public string Pintura { get; set; }
        public string Descripcion()
        {
            return $"{Nombre} - {Pintura} - ${Precio}";
        }   
    }

}

