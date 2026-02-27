using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoVanessa.Data;
using ProyectoVanessa.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ProyectoVanessa.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        public MainViewModel()
        {
            _context = new AppDbContext();
            Ingredientes = new ObservableCollection<Ingrediente>();
            Ingredientes.CollectionChanged += (s, e) => ActualizarTotalPorcentaje();
            CargarRecetas();
        }

        [ObservableProperty] private string nombreReceta;
        [ObservableProperty] private string nuevoIngNombre;
        [ObservableProperty] private string nuevoIngPorcentaje;
        [ObservableProperty] private double totalPorcentaje;
        [ObservableProperty] private Ingrediente ingredienteBase;
        [ObservableProperty] private string pesoConocido;
        [ObservableProperty] private ObservableCollection<Ingrediente> ingredientes;
        [ObservableProperty] private ObservableCollection<Receta> recetasGuardadas;
        [ObservableProperty] private Receta recetaSeleccionada;

        // Cargar recetas de SQLite
        private async Task CargarRecetas() =>
            RecetasGuardadas = new ObservableCollection<Receta>(await _context.Recetas.ToListAsync());

        partial void OnRecetaSeleccionadaChanged(Receta value)
        {
            if (value == null)
            {
                // Si se limpia la selección, reseteamos el total
                TotalPorcentaje = 0;
                return;
            }

            NombreReceta = value.Nombre;

            // Traemos los ingredientes de la base de datos
            var ings = _context.Ingredientes
                               .Where(i => i.RecetaId == value.Id)
                               .ToList();

            // Actualizamos la colección
            Ingredientes = new ObservableCollection<Ingrediente>(ings);

            // RE-SUSCRIBIR EL EVENTO: Al crear una nueva instancia de ObservableCollection, 
            // debemos volver a suscribirnos para que los futuros cambios sigan funcionando.
            Ingredientes.CollectionChanged += (s, e) => ActualizarTotalPorcentaje();

            // CALCULAR EL TOTAL INICIAL: 
            // Llamamos al método manualmente para que el Label se actualice al cargar
            ActualizarTotalPorcentaje();
        }

        [RelayCommand]
        private void AgregarIngrediente()
        {
            if (string.IsNullOrWhiteSpace(NuevoIngNombre) || !double.TryParse(NuevoIngPorcentaje, out double pct)) return;

            Ingredientes.Add(new Ingrediente { Nombre = NuevoIngNombre, Porcentaje = pct, Peso = 0 });
            NuevoIngNombre = string.Empty;
            NuevoIngPorcentaje = string.Empty;
        }

        [RelayCommand]
        private void EliminarIngrediente(Ingrediente ing) => Ingredientes.Remove(ing);

        private void ActualizarTotalPorcentaje() => TotalPorcentaje = Ingredientes.Sum(i => i.Porcentaje);

        [RelayCommand]
        private void CalcularPesos()
        {
            if (IngredienteBase == null || !double.TryParse(PesoConocido, out double pesoB)) return;

            // Regla de tres: (Peso Base / Porcentaje Base) * Porcentaje Objetivo
            double factor = pesoB / IngredienteBase.Porcentaje;

            foreach (var ing in Ingredientes)
            {
                ing.Peso = factor * ing.Porcentaje;
            }
        }

        [RelayCommand]
        private async Task GuardarReceta()
        {
            // 1. Validaciones previas
            if (Ingredientes.Count == 0)
            {
                await App.Current.MainPage.DisplayAlert("Error", "La receta debe tener al menos un ingrediente.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(NombreReceta))
            {
                await App.Current.MainPage.DisplayAlert("Error", "Debes poner un nombre a la receta.", "OK");
                return;
            }

            // 2. Guardar en la Base de Datos
            var nuevaReceta = new Receta { Nombre = NombreReceta };
            // Clonamos los ingredientes para que persistan en la DB antes de limpiar la UI
            foreach (var ing in Ingredientes)
            {
                nuevaReceta.Ingredientes.Add(new Ingrediente
                {
                    Nombre = ing.Nombre,
                    Porcentaje = ing.Porcentaje,
                    Peso = ing.Peso
                });
            }

            _context.Recetas.Add(nuevaReceta);
            await _context.SaveChangesAsync();

            // 3. Notificar éxito
            await App.Current.MainPage.DisplayAlert("Éxito", "Receta guardada correctamente", "OK");

            // 4. LIMPIEZA DE LA UI (Aquí ocurre la magia)
            LimpiarFormulario();

            // Actualizar el Picker de recetas guardadas para que aparezca la nueva
            CargarRecetas();
        }

        // Método auxiliar para resetear todas las variables de la vista
        private void LimpiarFormulario()
        {
            NombreReceta = string.Empty;
            NuevoIngNombre = string.Empty;
            NuevoIngPorcentaje = string.Empty;
            PesoConocido = string.Empty;
            IngredienteBase = null; // Esto limpia la selección del Picker de base

            // Limpiar la colección visual
            // Usamos .Clear() en lugar de crear una nueva instancia para mantener el Binding
            Ingredientes.Clear();

            // Nota: El Label de TotalPorcentaje se actualizará a 0% automáticamente 
            // gracias al evento CollectionChanged que configuramos en el constructor.
        }
    }
}
