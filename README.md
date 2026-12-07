# Amostras — Sistema de gestão em Blazor

<img src="banner-amostras.png" alt="Amostras — Sistema de gestão em Blazor" width="560" />

Sistema de gestão de amostras desenvolvido com **Blazor e .NET 8**. O aplicativo permite cadastrar amostras, acompanhar o status de cada registro e consultar relatórios. O repositório também inclui uma API REST para acessar esses dados.

[Ver a tela de amostras](https://github.com/user-attachments/assets/ca347ff0-9b7f-457c-b944-43e8ab8b8bca) · [Ver o relatório](https://github.com/user-attachments/assets/cca159c3-fe17-48be-ba62-7138da75012b)

## O que o sistema faz

- Cadastra e gerencia amostras com códigos únicos.
- Mantém os status usados no acompanhamento das amostras.
- Exibe um relatório com busca geral. Ao abrir, o relatório mostra as amostras finalizadas recebidas nos últimos 30 dias.
- Disponibiliza uma API versionada, com autenticação JWT e documentação no Swagger.

## Estrutura do repositório

| Projeto | Responsabilidade |
|---|---|
| `AppAmostras` | Interface em Blazor, acesso ao banco e autenticação com ASP.NET Core Identity. |
| `ApiAmostras` | API em ASP.NET Core para amostras, status e contas de usuário. |
| `AppAmostras.Teste` | Projeto de testes com xUnit e bUnit. |

## Executar localmente

Você precisa do **SDK .NET 8**, de uma instância do **SQL Server** e da ferramenta `dotnet ef` da série 8.x.

Configure `ConnectionStrings__DefaultConnection` com a conexão do seu banco local. O aplicativo e a API leem essa configuração. Para iniciar a API, configure também `Jwt__Key` com uma chave de desenvolvimento.

A partir da raiz do repositório, aplique as migrações do aplicativo:

```powershell
dotnet ef database update --project AppAmostras/AppAmostras.csproj
```

Depois, execute cada projeto em um terminal:

```powershell
dotnet run --project AppAmostras/AppAmostras.csproj --launch-profile https
```

```powershell
dotnet run --project ApiAmostras/ApiAmostras.csproj --launch-profile https
```

Com os perfis HTTPS, o [aplicativo Blazor](https://localhost:7036) abre na porta `7036` e o [Swagger da API](https://localhost:7141/swagger) na porta `7141`.

## Testes

```powershell
dotnet test AppAmostras.Teste/AppAmostras.Teste.csproj
```

## Autor

**Weiderson Mendes Queiroz - Analista Desenvolvedor .NET**

- [LinkedIn](https://www.linkedin.com/in/weiderson)
- [E-mail](mailto:weidersn@protonmail.com)
