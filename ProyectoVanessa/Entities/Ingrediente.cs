using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProyectoVanessa.Entities
{
    public partial class Ingrediente : ObservableObject
    {
        [Key]
        public int Id { get; set; }

        public string Nombre { get; set; }

        public double Porcentaje { get; set; }

        [ObservableProperty]
        private double peso; // El peso cambia dinámicamente al calcular

        public int RecetaId { get; set; }
    }
}
