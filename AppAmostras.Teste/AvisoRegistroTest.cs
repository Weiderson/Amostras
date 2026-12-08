using AppAmostras.Components;
using AppAmostras.Services;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

public class AvisoRegistroTest : TestContext
{
    [Theory]
    [InlineData(OperacaoRegistro.Inclusao, "success", "Registro incluído com sucesso.")]
    [InlineData(OperacaoRegistro.Alteracao, "info", "Registro alterado com sucesso.")]
    [InlineData(OperacaoRegistro.Exclusao, "warning", "Registro excluído com sucesso.")]
    public void ListaMostraConfirmacaoUmaVez(OperacaoRegistro operacao, string cor, string mensagem)
    {
        var avisos = new AvisosDeRegistro();
        Services.AddSingleton(avisos);
        avisos.Mostrar("/amostras", operacao);

        var outraLista = RenderComponent<AvisoRegistro>(p => p.Add(c => c.Lista, "/status"));
        Assert.Empty(outraLista.FindAll(".alert"));

        var lista = RenderComponent<AvisoRegistro>(p => p.Add(c => c.Lista, "/amostras"));
        Assert.Equal(mensagem, lista.Find($".col-md-6 .alert-{cor}[role=status]").TextContent.Trim());

        var reaberta = RenderComponent<AvisoRegistro>(p => p.Add(c => c.Lista, "/amostras"));
        Assert.Empty(reaberta.FindAll(".alert"));
    }
}
