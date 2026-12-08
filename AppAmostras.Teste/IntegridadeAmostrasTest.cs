using ApiAmostras.Application.DTOs;
using ApiAmostras.Controllers.v1;
using ApiAmostras.Domain.Interfaces;
using AppAmostras.Data;
using AppAmostras.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using static ApiAmostras.Services.ServicoResposta;

public class IntegridadeAmostrasTest
{
    [Fact]
    public void BancoProtegeCodigosDescricoesEAmostrasVinculadas()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=AmostrasTeste;Integrated Security=true")
            .Options);

        var amostra = db.Model.FindEntityType(typeof(Amostra))!;
        var status = db.Model.FindEntityType(typeof(Status))!;

        Assert.Contains(amostra.GetIndexes(), index => index.IsUnique &&
            index.Properties.Single().Name == nameof(Amostra.Codigo));
        Assert.Contains(status.GetIndexes(), index => index.IsUnique &&
            index.Properties.Single().Name == nameof(Status.Descricao));
        Assert.Equal(DeleteBehavior.NoAction, amostra.GetForeignKeys().Single().DeleteBehavior);
    }

    [Fact]
    public void BlazorEApiCompartilhamIndiceUnicoDeEmail()
    {
        using var app = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=AmostrasTeste;Integrated Security=true")
            .Options);
        using var api = new ApiAmostras.Infrastructure.ApplicationDbContext(
            new DbContextOptionsBuilder<ApiAmostras.Infrastructure.ApplicationDbContext>()
                .UseSqlServer("Server=localhost;Database=AmostrasTeste;Integrated Security=true")
                .Options);

        foreach (var db in new DbContext[] { app, api })
        {
            var conta = db.Model.GetEntityTypes().Single(e => e.GetTableName() == "AspNetUsers");
            var email = Assert.Single(conta.GetIndexes(), index => index.Properties.Single().Name == "NormalizedEmail");
            Assert.True(email.IsUnique);
            Assert.Equal("[NormalizedEmail] IS NOT NULL", email.GetFilter());

            foreach (var tabela in new[] { "Amostras", "Status" })
            {
                var registro = db.Model.GetEntityTypes().Single(e => e.GetTableName() == tabela);
                var versao = registro.FindProperty("Versao")!;
                Assert.True(versao.IsConcurrencyToken);
                Assert.Equal(Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAddOrUpdate, versao.ValueGenerated);
                Assert.Equal("rowversion", versao.GetColumnType());
            }
        }
    }

    [Theory]
    [InlineData(ErroOperacao.Inexistente, 404)]
    [InlineData(ErroOperacao.Invalido, 400)]
    [InlineData(ErroOperacao.Conflito, 409)]
    public async Task AtualizarAmostraRetornaOCodigoDaFalha(ErroOperacao erro, int httpStatus)
    {
        var repository = new Mock<IAmostraRepository>();
        repository.Setup(repo => repo.UpdateAsync(It.IsAny<ApiAmostras.Domain.Model.Amostra>()))
            .ReturnsAsync(new RespostaGeral(false, "Falha na operação.", erro));
        var controller = new AmostraController(repository.Object);

        var result = await controller.Update(12, new AmostraDTO { Id = 12, Versao = new byte[8] });

        Assert.Equal(httpStatus, Assert.IsAssignableFrom<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task AtualizarAmostraSemVersaoRetornaErroAntesDeGravar()
    {
        var repository = new Mock<IAmostraRepository>(MockBehavior.Strict);
        var controller = new AmostraController(repository.Object);

        Assert.IsType<BadRequestObjectResult>(await controller.Update(12, new AmostraDTO { Id = 12 }));
    }

    [Fact]
    public async Task ExcluirStatusEmUsoRetornaConflito()
    {
        var repository = new Mock<IStatusRepository>();
        repository.Setup(repo => repo.DeleteAsync(12))
            .ReturnsAsync(new RespostaGeral(false, "Status vinculado.", ErroOperacao.Conflito));
        var controller = new StatusController(repository.Object);

        var result = await controller.Delete(12);

        Assert.IsType<ConflictObjectResult>(result);
    }
}
