using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Libreria.Modelos
{
    public class Pais
    {
        [Key] public int Id { get; set; }

        public string Nombre_Pais { get; set; }
        //Lista de autores que pertenecen a este pais

        List<Autor>? Autores { get; set; } = new List<Autor>();
    }
}
