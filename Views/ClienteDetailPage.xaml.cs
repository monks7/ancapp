using AncestralApp.Models;
using AncestralApp.ViewModels;

namespace AncestralApp.Views;

public partial class ClienteDetailPage : ContentPage
{
    private readonly ClienteDetailViewModel _vm;

    public ClienteDetailPage(Cliente cliente, bool isNew)
    {
        InitializeComponent();
        _vm = ServiceHelper.Get<ClienteDetailViewModel>();
        BindingContext = _vm;
        // Espera a que cargue TiposPrecio y sincronice la selección
        Loaded += async (_, __) => await _vm.LoadAsync(cliente, isNew);
    }
}
