using AncestralApp.Models;
using AncestralApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AncestralApp.ViewModels;

public partial class ClientesViewModel : ObservableObject
{
    private readonly ClienteService _clienteService;

    //cache completo para filtrr en memoria
    private List<Cliente> _all = new();

    public ObservableCollection<Cliente> Clientes { get; set; } = new();

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? searchText;

    // filtros
    [ObservableProperty] private string? filterTipoCliente;      // "Fijo"/"Eventual"/null
    [ObservableProperty] private short? filterTipoPrecioId;     // id_tipo_precio o null
    [ObservableProperty] private bool filterSoloSaldoPositivo; // true/false

    public ClientesViewModel(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [RelayCommand]
    public async Task LoadClientesAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            //Clientes.Clear();
            //var rows = await _clienteService.GetActiveAsync();
            //foreach (var c in rows) Clientes.Add(c);
            _all = await _clienteService.GetActiveAsync();
            ApplyFilters();
        }
        finally
        {
            IsBusy = false;
        }
    }


    partial void OnSearchTextChanged(string? value) => ApplyFilters();
    partial void OnFilterTipoClienteChanged(string? value) => ApplyFilters();
    partial void OnFilterTipoPrecioIdChanged(short? value) => ApplyFilters();
    partial void OnFilterSoloSaldoPositivoChanged(bool value) => ApplyFilters();

    public void ApplyFilters()
    {
        IEnumerable<Cliente> q = _all;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var s = SearchText.Trim().ToLowerInvariant();
            q = q.Where(c => (c.NombreCliente ?? "").ToLowerInvariant().Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(FilterTipoCliente))
            q = q.Where(c => string.Equals(c.TipoCliente, FilterTipoCliente, StringComparison.OrdinalIgnoreCase));
        if (FilterTipoPrecioId.HasValue)
            q = q.Where(c => c.TipoPrecio == FilterTipoPrecioId.Value);
        if (FilterSoloSaldoPositivo)
            q = q.Where(c => c.SaldoCliente > 0);

        Clientes.Clear();
        foreach (var c in q.OrderBy(c => c.NombreCliente))
            Clientes.Add(c);
    }
}
