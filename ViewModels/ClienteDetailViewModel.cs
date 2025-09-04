using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AncestralApp.Models;
using AncestralApp.Services;
using System.Collections.ObjectModel;

namespace AncestralApp.ViewModels;

public partial class ClienteDetailViewModel : ObservableObject
{
    private readonly ClienteService _clienteService;
    private readonly TipoPrecioService _tipoPrecioService;

    public ObservableCollection<TipoPrecio> TiposPrecio { get; set; } = new();

    // Picker “enum” Fijo/Eventual
    public IReadOnlyList<string> TiposCliente { get; } = new[] { "Eventual", "Fijo" };

    [ObservableProperty] private Cliente model = new();
    [ObservableProperty] private bool isNew;
    [ObservableProperty] private TipoPrecio? selectedTipoPrecio;

    public ClienteDetailViewModel(ClienteService clienteService, TipoPrecioService tipoPrecioService)
    {
        _clienteService = clienteService;
        _tipoPrecioService = tipoPrecioService;
    }

    public async Task LoadAsync(Cliente cliente, bool isNew)
    {
        Model = cliente;
        IsNew = isNew;

        // Defaults al crear
        if (IsNew)
        {
            Model.TipoCliente ??= "Eventual";
            Model.BarrilCliente = 0;
            Model.Co2Cliente ??= 0;
            Model.SaldoCliente = 0m;
            // No setear aniversario => queda null
            // Active no se muestra en UI
        }

        // Tipos de precio
        TiposPrecio.Clear();
        var tipos = await _tipoPrecioService.GetAllAsync();
        foreach (var t in tipos) TiposPrecio.Add(t);

        // Sincroniza selección con el FK
        SelectedTipoPrecio = Model.TipoPrecio.HasValue
            ? TiposPrecio.FirstOrDefault(t => t.IdTipoPrecio == Model.TipoPrecio.Value)
            : null;
    }
    public async void Load(Cliente cliente, bool isNew)
    {
        Model = cliente;
        IsNew = isNew;

        // Carga de tipos
        TiposPrecio.Clear();
        var tipos = await _tipoPrecioService.GetAllAsync();
        foreach (var t in tipos) TiposPrecio.Add(t);

        // Sincroniza selección inicial
        if (Model.TipoPrecio.HasValue)
            SelectedTipoPrecio = TiposPrecio.FirstOrDefault(t => t.IdTipoPrecio == Model.TipoPrecio.Value);
        else
            SelectedTipoPrecio = TiposPrecio.FirstOrDefault(); // opcional: default
    }
    partial void OnSelectedTipoPrecioChanged(TipoPrecio? value)
    {
        Model.TipoPrecio = value?.IdTipoPrecio;
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Model.NombreCliente))
        {
            await Shell.Current.DisplayAlert("Validación", "El nombre es obligatorio.", "OK");
            return;
        }

        // Guarda
        Model = IsNew
            ? await _clienteService.InsertAsync(Model)
            : await _clienteService.UpdateAsync(Model);

        await Shell.Current.DisplayAlert("OK", "Cliente guardado.", "Cerrar");
        await Shell.Current.Navigation.PopAsync();
    }

    [RelayCommand]
    public async Task CancelAsync() => await Shell.Current.Navigation.PopAsync();
}
