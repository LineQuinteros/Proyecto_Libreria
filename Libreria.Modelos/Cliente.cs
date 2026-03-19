using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Libreria.Modelos
{
    public class Cliente
    {

        [Key] public int id { get; set; }

        public string Nombre_cliente { get; set; }
        public string Apellido_cliente { get; set; }
        public string Correo_cliente { get; set; }

        public string Nombre_Usuario { get; set; }
        public string Constrasena_Cliente { get; set; }


        List<Prestamo>? Prestamos { get; set; } = new List<Prestamo>();


    }
}
