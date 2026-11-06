using TdeLoja.Helpers;
using TdeLoja.Models;
using TdeLoja.Services;

namespace TdeLoja.Views;

public partial class ClientePage : ContentPage
{
    private readonly ClienteService _svc;
    private int _codigo;

    public ClientePage(ClienteService svc)
    {
        InitializeComponent();
        _svc = svc;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.ExecutarAsync(RecarregarAsync);
    }

    private async Task RecarregarAsync() => ListaView.ItemsSource = await _svc.ListarAsync();

    private void Limpar()
    {
        _codigo = 0;
        NomeEntry.Text = RgEntry.Text = TelEntry.Text = "";
        CodigoLabel.Text = "Novo cliente";
        ListaView.SelectedItem = null;
    }

    private async void OnSalvar(object? sender, EventArgs e) => await this.ExecutarAsync(async () =>
    {
        if (!long.TryParse(RgEntry.Text, out var rg))
            throw new ValidationException("O RG deve conter apenas números.");

        var cliente = new Cliente
        {
            CodigoCliente = _codigo,
            Nome = NomeEntry.Text?.Trim() ?? "",
            RG = rg,
            Telefone = TelEntry.Text?.Trim() ?? ""
        };

        await _svc.SalvarAsync(cliente);
        Limpar();
        await RecarregarAsync();
        await DisplayAlert("Sucesso", "Cliente salvo.", "OK");
    });

    private void OnNovo(object? sender, EventArgs e) => Limpar();

    private async void OnExcluir(object? sender, EventArgs e) => await this.ExecutarAsync(async () =>
    {
        if (_codigo == 0)
            throw new ValidationException("Selecione um cliente na lista para excluir.");
        if (!await DisplayAlert("Confirmar", "Excluir este cliente?", "Sim", "Não")) return;

        await _svc.ExcluirAsync(_codigo);
        Limpar();
        await RecarregarAsync();
    });

    private void OnSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Cliente c) return;
        _codigo = c.CodigoCliente;
        NomeEntry.Text = c.Nome;
        RgEntry.Text = c.RG.ToString();
        TelEntry.Text = c.Telefone;
        CodigoLabel.Text = $"Editando cliente #{c.CodigoCliente}";
    }
}
