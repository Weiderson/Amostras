using Amostras.Shared;
using AppAmostras.Components;
using AppAmostras.Components.Account;
using AppAmostras.Data;
using AppAmostras.Repositories;
using AppAmostras.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registra os serviços da aplicação.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddScoped<IArquivoService, ArquivoService>();
builder.Services.AddScoped<AvisosDeRegistro>();
builder.Services.AddScoped<IStatusRepository, StatusRepository>();
builder.Services.AddScoped<IAmostraRepository, AmostraRepository>();

builder.Services.AddBlazorBootstrap();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

//builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<ErrosDeConta>()
    .AddUserStore<ContaComEmailUnico<ApplicationUser, ApplicationDbContext>>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddAmostrasEmail<ApplicationUser>(builder.Configuration, builder.Environment);

var app = builder.Build();
app.UseRequestLocalization("pt-BR");

// Configura o processamento das requisições HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // O prazo padrão do HSTS é de 30 dias. Consulte https://aka.ms/aspnetcore-hsts para configurar a produção.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Registra as rotas usadas pelas páginas de conta.
app.MapAdditionalIdentityEndpoints();

//app.MapRazorPages();
//app.MapControllers();

app.Run();
