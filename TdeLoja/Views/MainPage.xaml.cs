namespace TdeLoja.Views;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private async void OnClientes(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ClientePage));
    private async void OnProdutos(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ProdutoPage));
    private async void OnCompra(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(CompraPage));
}
