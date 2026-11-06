using TdeLoja.Services;

namespace TdeLoja.Helpers;

public static class PageExtensions
{
    /// <summary>Executa a ação e mostra alertas para erros de validação ou inesperados.</summary>
    public static async Task ExecutarAsync(this Page page, Func<Task> acao)
    {
        try { await acao(); }
        catch (ValidationException ex) { await page.DisplayAlert("Dados inválidos", ex.Message, "OK"); }
        catch (Exception ex) { await page.DisplayAlert("Erro", ex.Message, "OK"); }
    }
}
