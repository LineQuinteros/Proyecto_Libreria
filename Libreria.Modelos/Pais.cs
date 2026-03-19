using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Libreria.Modelos
{
    public class Pais
    {

        [Key] public int Id { get; set; }
        public string Nombre_pais { get; set; }

        //Lista de Autores
        List<Autor>? Autores { get; set; } = new List<Autor>();
    }
}
