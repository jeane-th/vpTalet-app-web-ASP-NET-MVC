using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Repositories;
using vpTalent.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSession();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
    );
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<VacanteRepository>();
builder.Services.AddScoped<VacanteService>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<PostulanteRepository>();
builder.Services.AddScoped<PostulanteService>();
builder.Services.AddScoped<ProcesoRepository>();
builder.Services.AddScoped<ProcesoService>();
builder.Services.AddScoped<ParticipacionProcesoRepository>();
builder.Services.AddScoped<ParticipacionProcesoService>();
builder.Services.AddScoped<EntrevistaRepository>();
builder.Services.AddScoped<EntrevistaService>();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
