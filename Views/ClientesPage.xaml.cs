using AncestralApp.Models;
using AncestralApp.Services;
using AncestralApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AncestralApp.Views;

public partial class ClientesPage : ContentPage
{
    private ClientesViewModel _vm;

    public ClientesPage()
    {
        InitializeComponent();
        _vm = ServiceHelper.Get<ClientesViewModel>();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //if (!_vm.Clientes.Any())
        await _vm.LoadClientesAsync(); //recarga SIEMPRE al volver (para ver nuevos/editados)
    }

    private async void OnNuevoClicked(object sender, EventArgs e)
    {
        var nuevo = new Cliente
        {
            Active = true,
            BarrilCliente = 0,
            Co2Cliente = 0,
            SaldoCliente = 0m,
            IdExternal = Guid.NewGuid().ToString(),
            TipoCliente = "Eventual"
        };
        await Navigation.PushAsync(new ClienteDetailPage(nuevo, isNew: true));
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Cliente selected)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Navigation.PushAsync(new ClienteDetailPage(selected, isNew: false));
        }
    }

    private async void OnFiltrarClicked(object sender, EventArgs e)
    {
        // Secuencia simple de hojas de acción (rápido y funcional)
        var tipo = await DisplayActionSheet("Tipo de cliente", "Cancelar", null, "Todos", "Fijo", "Eventual");
        if (tipo is "Fijo" or "Eventual") _vm.FilterTipoCliente = tipo;
        else if (tipo == "Todos") _vm.FilterTipoCliente = null;

        // Tipo de precio (carga desde servicio)
        var tipoSvc = ServiceHelper.Get<TipoPrecioService>();
        var tipos = await tipoSvc.GetAllAsync();
        var opciones = new List<string> { "Todos" };
        opciones.AddRange(tipos.Select(t => $"{t.IdTipoPrecio} - {t.Nombre ?? t.Descripcion ?? "Sin nombre"}"));
        var elegido = await DisplayActionSheet("Tipo de precio", "Cancelar", null, opciones.ToArray());
        if (elegido == "Todos") _vm.FilterTipoPrecioId = null;
        else if (!string.IsNullOrWhiteSpace(elegido))
        {
            var idStr = elegido.Split('-')[0].Trim();
            if (short.TryParse(idStr, out var id)) _vm.FilterTipoPrecioId = id;
        }

        // Saldo
        var saldo = await DisplayActionSheet("Saldo", "Cancelar", null, "Todos", "Solo saldo > 0");
        _vm.FilterSoloSaldoPositivo = saldo == "Solo saldo > 0";

        _vm.ApplyFilters();
    }
}
