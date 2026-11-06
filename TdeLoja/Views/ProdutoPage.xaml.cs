using TdeLoja.Helpers;
using TdeLoja.Models;
using TdeLoja.Services;

namespace TdeLoja.Views;

public partial class ProdutoPage : ContentPage
{
    private readonly ProdutoService _svc;
    private int _codigo;

    public ProdutoPage(ProdutoService svc)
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
        NomeEntry.Text = TipoEntry.Text = PrecoEntry.Text = EstoqueEntry.Text = "";
        CodigoLabel.Text = "Novo produto";
        ListaView.SelectedItem = null;
    }

    private async void OnSalvar(object? sender, EventArgs e) => await this.ExecutarAsync(async () =>
    {
        if (!decimal.TryParse(PrecoEntry.Text, out var preco))
            throw new ValidationException("Preço inválido. Use apenas números (ex.: 19,90).");
        if (!int.TryParse(EstoqueEntry.Text, out var estoque))
            throw new ValidationException("O estoque deve ser um número inteiro.");

        var produto = new Produto
        {
            CodigoProduto = _codigo,
            NomeProduto = NomeEntry.Text?.Trim() ?? "",
            Tipo = TipoEntry.Text?.Trim() ?? "",
            Preco = preco,
            QtdEstoque = estoque
        };

        await _svc.SalvarAsync(produto);
        Limpar();
        await RecarregarAsync();
        await DisplayAlert("Sucesso", "Produto salvo.", "OK");
    });

    private void OnNovo(object? sender, EventArgs e) => Limpar();

    private async void OnExcluir(object? sender, EventArgs e) => await this.ExecutarAsync(async () =>
    {
        if (_codigo == 0)
            throw new ValidationException("Selecione um produto na lista para excluir.");
        if (!await DisplayAlert("Confirmar", "Excluir este produto?", "Sim", "Não")) return;

        await _svc.ExcluirAsync(_codigo);
        Limpar();
        await RecarregarAsync();
    });

    private void OnSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Produto p) return;
        _codigo = p.CodigoProduto;
        NomeEntry.Text = p.NomeProduto;
        TipoEntry.Text = p.Tipo;
        PrecoEntry.Text = p.Preco.ToString("0.##");
        EstoqueEntry.Text = p.QtdEstoque.ToString();
        CodigoLabel.Text = $"Editando produto #{p.CodigoProduto}";
    }
}
