using TdeLoja.Views;

namespace TdeLoja;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ClientePage), typeof(ClientePage));
        Routing.RegisterRoute(nameof(ProdutoPage), typeof(ProdutoPage));
        Routing.RegisterRoute(nameof(CompraPage), typeof(CompraPage));
    }
}
