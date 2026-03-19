using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Libreria.Modelos
{
    public class Autor
    {
        [Key] public int Id { get; set; }
        public string NOmobres_Autor { get; set; }
        public string Apellido_Autor { get; set; }
        public DateTime Fecha_Nacimiento { get; set; }

        //llave foranea 
        [ForeignKey("PaisId")]
        public int PaisId { get; set; }

        // L a incognita para que acepte nulos
        public Pais? Pais { get; set; }

        List<Libro>? Libros { get; set; } = new List<Libro>();
    }
}
