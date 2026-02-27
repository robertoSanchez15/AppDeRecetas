using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProyectoVanessa.Entities
{
    public class Receta
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<Ingrediente> Ingredientes { get; set; } = new();
    }
}
