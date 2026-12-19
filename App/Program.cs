using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// Add services to the container.
builder.Services.AddControllersWithViews();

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

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

//O app tem uma tela só, no endereço inicial
app.MapControllerRoute(
    name: "inicio",
    pattern: "",
    defaults: new { controller = "Cascos", action = "Index" });

app.Run();
