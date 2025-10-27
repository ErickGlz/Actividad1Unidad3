
using Actividad1Unidad3.Models.Entities;
using Actividad1Unidad3.Services;
using Actividad1Unidad3.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();
builder.Services.AddDbContext<AnimalesContext>();
builder.Services.AddScoped<ClasesService>();
builder.Services.AddScoped<EspeciesServices>();
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));

var app = builder.Build();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapDefaultControllerRoute();
app.UseStaticFiles();
app.Run();
