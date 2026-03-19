using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Libreria.Modelos
{
    public class Libro
    {
        [Key]
        public int Id { get; set; } // Agregas el nuevo ID serial

        [Required]
        public string Titulo_Libro { get; set; } // Ya no es [Key]

        public int stock_Libro { get; set; }



        [ForeignKey("AutorId")]
        public int AutorId { get; set; }
        public Autor? Autor { get; set; }

        [ForeignKey("bibliotecaId")]
        public int BibliotecaId { get; set; }

        public Biblioteca? Biblioteca { get; set; }



        List<Prestamo>? Prestamos { get; set; } = new List<Prestamo>();


    }
}
