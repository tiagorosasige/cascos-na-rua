using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;
using VendaERP.Core.Security;

var builder = WebApplication.CreateBuilder(args);


// Conexão usada só no seu computador. Ela fica no appsettings.Local.json, que o Git ignora e que não vai
// para o servidor. No servidor a conexão vem da licença de quem abriu o app.
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

// Uma conexão por licença. O DBAccess de cada requisição recebe o banco da licença que está na sessão.
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ConexoesPorLicenca>();
builder.Services.AddSingleton<VisualDoParceiro>();
builder.Services.AddScoped(servicos => new DBAccess(LicencaMiddleware.BancoAtual(servicos.GetRequiredService<IHttpContextAccessor>().HttpContext)));

// DADOS_DE_EXEMPLO=1, só em desenvolvimento: os dados ficam na memória e nada vai ao banco.
var dadosDeExemplo = builder.Environment.IsDevelopment() && builder.Configuration["DADOS_DE_EXEMPLO"] == "1";

// Add services to the container.
// Todo envio que não seja GET precisa do código antifalsificação que os formulários do app carregam.
builder.Services.AddControllersWithViews(opcoes =>
{
    // No modo de exemplo a prévia não manda cookie, e os formulários vão sem o código.
    if (!dadosDeExemplo)
        opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Campo de valor aceita "1.234,56".
    opcoes.ModelBinderProviders.Insert(0, new NumeroBrasileiroBinderProvider());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(erro => erro.Run(contexto =>
    {
        contexto.Response.ContentType = "text/plain; charset=utf-8";
        return contexto.Response.WriteAsync("Algo deu errado. Tente de novo.");
    }));
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Os cabeçalhos impedem abrir o app dentro de um quadro, e a prévia do modo de exemplo é um quadro.
if (!dadosDeExemplo)
    app.UseMiddleware<CabecalhosDeSeguranca>();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Precisa ficar antes do UseRouting: é aqui que a requisição ganha a licença, ou vira a tela de aviso.
// Só com DADOS_DE_EXEMPLO=1, em desenvolvimento, o app abre sem licença: nesse modo nada vai ao banco.
if (!dadosDeExemplo)
    app.UseMiddleware<LicencaMiddleware>();

app.UseRouting();

app.UseAuthorization();

// As telas de aviso e de sessão do modelo
app.MapControllerRoute(
    name: "licenca",
    pattern: "Licenca/{action=Aviso}",
    defaults: new { controller = "Licenca" });

//O app tem uma tela só, no endereço inicial
app.MapControllerRoute(
    name: "inicio",
    pattern: "",
    defaults: new { controller = "Cascos", action = "Index" });

await app.RunAsync();
