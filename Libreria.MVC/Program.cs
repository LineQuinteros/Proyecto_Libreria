using API_Consumer;
using Libreria.API;
using Libreria.Modelos;


Crud<Pais>.EndPoint = "http://localhost:5259/api/Paises";
Crud<Autor>.EndPoint = "http://localhost:5259/api/Autores";
Crud<Biblioteca>.EndPoint = "http://localhost:5259/api/Bibliotecas";
Crud<Cliente>.EndPoint = "http://localhost:5259/api/Clientes";
Crud<Libro>.EndPoint = "http://localhost:5259/api/Libros";
Crud<Prestamo>.EndPoint = "http://localhost:5259/api/Prestamos";



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
