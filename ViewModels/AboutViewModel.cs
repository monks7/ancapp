using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AncestralApp.ViewModels;

public partial class AboutViewModel : ObservableObject
{
    [ObservableProperty] private string mensaje = "Hola, MAUI + MVVM listo.";

    [RelayCommand]
    private void Refrescar()
    {
        Mensaje = $"Actualizado: {DateTime.Now:T}";
    }
}