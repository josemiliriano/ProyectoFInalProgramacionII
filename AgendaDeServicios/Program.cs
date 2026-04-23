using Application.Email;
using Application.Persona;
using Application.Phone;
using Application.Process;
using Application.UsuariosContactos;
using Domain.Entities;
using Infraestructure.Data;
using Infraestructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MyDataContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped(typeof(GeneralRepository<>));
builder.Services.AddScoped<IPersonAppService, PersonAppService>();
builder.Services.AddScoped<IUserAppServices, UserAppService>();
builder.Services.AddScoped<IEmailAppService, EmailAppService>();
builder.Services.AddScoped<IPhoneAppService, PhoneAppService>();
builder.Services.AddScoped<IProcessAppService, ProcessAppService>();
builder.Services.AddSession();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MyDataContext>();

    if (!context.Users.Any())
    {
        // Crear persona primero
        var person = new Person
        {
            Name = "Admin",
            LastName = "Sistema",
            Address = "N/A",
            CreationTime = DateTime.Now
        };

        context.Persons.Add(person);
        context.SaveChanges();

        // Crear usuario
        var user = new Usuario
        {
            PersonaId = person.Id,
            Email = "admin@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Activo = true
        };

        context.Users.Add(user);
        context.SaveChanges();
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
