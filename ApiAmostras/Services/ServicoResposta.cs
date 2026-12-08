using System.Text.Json.Serialization;

namespace ApiAmostras.Services;

public class ServicoResposta
{
    public enum ErroOperacao { Invalido, Inexistente, Conflito }

    public record class RespostaGeral(
        bool Flag,
        string Message,
        [property: JsonIgnore] ErroOperacao? Erro = null);

    public record class RespostaLogin(bool Flag, string? Token, string Message)
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool RequerSegundoFator { get; init; }
    }
}
