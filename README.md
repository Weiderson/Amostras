# Amostras — Sistema de gestão em Blazor

Sistema de gestão de amostras desenvolvido com **Blazor e .NET 8**. O aplicativo permite cadastrar amostras, acompanhar o status de cada registro e consultar relatórios. O repositório também inclui uma API REST para acessar esses dados.

[Ver a tela de amostras](https://github.com/user-attachments/assets/ca347ff0-9b7f-457c-b944-43e8ab8b8bca) · [Ver o relatório](https://github.com/user-attachments/assets/cca159c3-fe17-48be-ba62-7138da75012b)

## O que o sistema faz

- Cadastra e gerencia amostras com códigos únicos.
- Mantém os status usados no acompanhamento das amostras. Para excluir um status em uso, mova primeiro as amostras vinculadas.
- Exibe um relatório com busca geral. Ao abrir, o relatório mostra as amostras dos últimos 30 dias com um status marcado como finalizado.
- Disponibiliza uma API versionada, com autenticação JWT e documentação no Swagger.

## Estrutura do repositório

| Projeto | Responsabilidade |
|---|---|
| `AppAmostras` | Interface em Blazor, acesso ao banco e autenticação com ASP.NET Core Identity. |
| `ApiAmostras` | API em ASP.NET Core para amostras, status e contas de usuário. |
| `AppAmostras.Teste` | Projeto de testes com xUnit e bUnit. |

## Guias do projeto

O [Guia da API Amostras](Docs/Guia-API-Amostras.html) explica `get` e `set`, `async` e `await`, `try` e `catch` e os códigos HTTP. Inclui exemplos em C# e um simulador de respostas.

O [guia de TypeScript no Amostras](Docs/TypeScript-no-Amostras.html) mostra como migrar o JavaScript usado no download do relatório para um módulo TypeScript integrado ao Blazor. Inclui o código atual, a proposta e as etapas de compilação.

## Executar localmente

Você precisa do **SDK .NET 8**, de uma instância do **SQL Server** e da ferramenta `dotnet ef` da série 8.x.

Configure `ConnectionStrings__DefaultConnection` para o Blazor e a API usarem o mesmo banco local. Em desenvolvimento, a API gera uma chave JWT temporária quando `Jwt__Key` está vazia. Os tokens dessa sessão expiram ao reiniciar a API.

A partir da raiz do repositório, aplique as migrações do aplicativo:

```powershell
dotnet ef database update --project AppAmostras/AppAmostras.csproj
```

Se já houver dados, faça um backup antes de aplicar a migração. Ela mantém os registros e marca os status existentes chamados `Finalizada`. Se houver códigos ou descrições duplicados, ou códigos com mais de 450 caracteres, ajuste os registros indicados e execute o comando novamente.

Depois, execute cada projeto em um terminal:

```powershell
dotnet run --project AppAmostras/AppAmostras.csproj --launch-profile https
```

```powershell
dotnet run --project ApiAmostras/ApiAmostras.csproj --launch-profile https
```

Com os perfis HTTPS, o [aplicativo Blazor](https://localhost:7036) abre na porta `7036` e o [Swagger da API](https://localhost:7141/swagger) na porta `7141`.

Em desenvolvimento, sem SMTP configurado, o Blazor mostra o link de confirmação após criar a conta. Na API, abra `linkConfirmacao` retornado por `POST /api/v1/UsuarioConta/registrar` antes de fazer login.

A atualização também cria um índice único para os e-mails das contas. Se o banco já tiver contas com o mesmo e-mail, confira quais registros precisam ser corrigidos antes de aplicar a migração. A atualização mantém essas contas intactas. Esta consulta lista os e-mails que precisam ser conferidos:

```sql
SELECT NormalizedEmail, COUNT(*) AS Contas
FROM dbo.AspNetUsers
WHERE NormalizedEmail IS NOT NULL
GROUP BY NormalizedEmail
HAVING COUNT(*) > 1;
```

## Configuração em produção

Configure `Jwt__Key` na API com um segredo aleatório de pelo menos 32 bytes. Use uma chave nova em instalações que usavam a chave do repositório. A troca invalida os tokens emitidos com a chave anterior.

Para enviar os links de confirmação, configure `Email__Host`, `Email__Port` (o padrão é `587`), `Email__From` e `Email__PublicOrigin` em cada projeto. A origem é a URL HTTPS pública do próprio serviço, como `https://app.exemplo.com` ou `https://api.exemplo.com`. Para SMTP autenticado, configure também `Email__UserName` e `Email__Password` como segredos do ambiente. O envio usa STARTTLS.

## Atualizações pela API

Antes de editar uma amostra ou status, faça um `GET` do registro. No `PUT`, envie também o campo `versao` devolvido pela API. Se outro usuário gravar primeiro, a API devolve `409 Conflict`. Consulte o registro novamente para decidir quais mudanças salvar.

Para contas com autenticação em duas etapas ativa, informe `codigoAutenticador` junto com o e-mail e a senha em `POST /api/v1/UsuarioConta/login`. A resposta indica `requerSegundoFator` quando o código precisa ser informado. Tokens emitidos antes desta atualização exigem um novo login.

A recuperação de senha e o reenvio de confirmação requerem a configuração SMTP acima, inclusive no desenvolvimento.

## Testes

```powershell
dotnet test AppAmostras.Teste/AppAmostras.Teste.csproj
```

## Autor

**Weiderson Mendes Queiroz - Analista Desenvolvedor .NET**

- [LinkedIn](https://www.linkedin.com/in/weiderson)
- [E-mail](mailto:weidersn@protonmail.com)
