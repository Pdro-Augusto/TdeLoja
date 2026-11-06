using System.Collections.ObjectModel;
using TdeLoja.Helpers;
using TdeLoja.Models;
using TdeLoja.Services;

namespace TdeLoja.Views;

public record CompraLista(Compra Compra, string Texto);

public partial class CompraPage : ContentPage
{
    private readonly CompraService _compras;
    private readonly ClienteService _clientes;
    private readonly ProdutoService _produtos;

    private readonly ObservableCollection<ItemLinha> _itens = new();
    private List<Cliente> _listaClientes = new();
    private List<Produto> _listaProdutos = new();
    private int _codigoCompra;

    public CompraPage(CompraService compras, ClienteService clientes, ProdutoService produtos)
    {
        InitializeComponent();
        _compras = compras;
        _clientes = clientes;
        _produtos = produtos;
        ItensView.ItemsSource = _itens;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.ExecutarAsync(CarregarAsync);
    }

    private async Task CarregarAsync()
    {
        _listaClientes = await _clientes.ListarAsync();
        _listaProdutos = await _produtos.ListarAsync();
        ClientePicker.ItemsSource = _listaClientes;
        ProdutoPicker.ItemsSource = _listaProdutos;

        var compras = await _compras.ListarAsync();
        ComprasView.ItemsSource = compras.Select(c => new CompraLista(c,
            $"#{c.CodigoCompra} | {c.DataCompra:dd/MM/yyyy} | " +
            $"{_listaClientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente)?.Nome ?? "?"} | {c.ValorTotal:C}"))
            .ToList();
    }

    private async Task LimparAsync()
    {
        _codigoCompra = 0;
        _itens.Clear();
        QtdEntry.Text = "";
        DataPicker.Date = DateTime.Today;
        TituloLabel.Text = "Nova compra";
        AtualizarTotal();
        await CarregarAsync();          // recarrega listas (estoque atualizado)
        ClientePicker.SelectedItem = null;
        ProdutoPicker.SelectedItem = null;
    }

    private void AtualizarTotal() =>
        TotalLabel.Text = $"Total: {_itens.Sum(i => i.ValorParcial):C}";

    // ---------- itens (em memória até salvar a compra) ----------
    private async void OnAdicionarItem(object? sender, EventArgs e) => await this.ExecutarAsync(() =>
    {
        if (ProdutoPicker.SelectedItem is not Produto p)
            throw new ValidationException("Selecione um produto.");
        if (!int.TryParse(QtdEntry.Text, out var qtd) || qtd <= 0)
            throw new ValidationException("A quantidade deve ser um inteiro maior que zero.");

        var novo = new ItemLinha
        {
            CodigoProduto = p.CodigoProduto,
            NomeProduto = p.NomeProduto,
            Quantidade = qtd,
            ValorParcial = p.Preco * qtd
        };

        var existente = _itens.FirstOrDefault(i => i.CodigoProduto == p.CodigoProduto);
        if (existente != null) _itens[_itens.IndexOf(existente)] = novo;   // atualiza
        else _itens.Add(novo);                                              // cria

        QtdEntry.Text = "";
        AtualizarTotal();
        return Task.CompletedTask;
    });

    private async void OnRemoverItem(object? sender, EventArgs e) => await this.ExecutarAsync(() =>
    {
        if (ItensView.SelectedItem is not ItemLinha item)
            throw new ValidationException("Selecione um item da lista para remover.");
        _itens.Remove(item);
        AtualizarTotal();
        return Task.CompletedTask;
    });

    private void OnItemSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ItemLinha i) return;
        ProdutoPicker.SelectedItem = _listaProdutos.FirstOrDefault(p => p.CodigoProduto == i.CodigoProduto);
        QtdEntry.Text = i.Quantidade.ToString();
    }

    // ---------- compra ----------
    private async void OnSalvar(object? sender, EventArgs e) => await this.ExecutarAsync(async () =>
    {
        if (ClientePicker.SelectedItem is not Cliente cliente)
            throw new ValidationException("Selecione um cliente.");

        var compra = new Compra
        {
            CodigoCompra = _codigoCompra,
            CodigoCliente = cliente.CodigoCliente,
            DataCompra = Convert.ToDateTime(DataPicker.Date)
        };
        var itens = _itens.Select(i => new ItemCompra
        {
            CodigoProduto = i.CodigoProduto,
            Quantidade = i.Quantidade
        }).ToList();

        await _compras.SalvarAsync(compra, itens);
        await LimparAsync();
        await DisplayAlert("Sucesso", "Compra salva.", "OK");
    });

    private async void OnNova(object? sender, EventArgs e) => await this.ExecutarAsync(LimparAsync);

    private async void OnExcluir(object? sender, EventArgs e) => await this.ExecutarAsync(async () =>
    {
        if (_codigoCompra == 0)
            throw new ValidationException("Selecione uma compra registrada para excluir.");
        if (!await DisplayAlert("Confirmar", "Excluir esta compra? O estoque será devolvido.", "Sim", "Não")) return;

        await _compras.ExcluirAsync(_codigoCompra);
        await LimparAsync();
    });

    private async void OnCompraSelecionada(object? sender, SelectionChangedEventArgs e) =>
        await this.ExecutarAsync(async () =>
        {
            if (e.CurrentSelection.FirstOrDefault() is not CompraLista sel) return;

            var c = sel.Compra;
            _codigoCompra = c.CodigoCompra;
            ClientePicker.SelectedItem = _listaClientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente);
            DataPicker.Date = c.DataCompra;
            TituloLabel.Text = $"Editando compra #{c.CodigoCompra}";

            _itens.Clear();
            foreach (var it in await _compras.ListarItensAsync(c.CodigoCompra))
            {
                var p = _listaProdutos.FirstOrDefault(x => x.CodigoProduto == it.CodigoProduto);
                _itens.Add(new ItemLinha
                {
                    CodigoProduto = it.CodigoProduto,
                    NomeProduto = p?.NomeProduto ?? $"Produto {it.CodigoProduto}",
                    Quantidade = it.Quantidade,
                    ValorParcial = it.ValorParcial
                });
            }
            AtualizarTotal();
        });
}
