namespace AppAmostras.Services;

public enum OperacaoRegistro
{
    Inclusao,
    Alteracao,
    Exclusao
}

public sealed class AvisosDeRegistro
{
    private (string Lista, OperacaoRegistro Operacao)? pendente;

    public void Mostrar(string lista, OperacaoRegistro operacao) => pendente = (lista, operacao);

    public OperacaoRegistro? Consumir(string lista)
    {
        if (pendente is not { } aviso || aviso.Lista != lista)
        {
            return null;
        }

        pendente = null;
        return aviso.Operacao;
    }
}
