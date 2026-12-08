using Kutuphane.VeriErisimi;
using Library.API.Servisler;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servisler (Dependency Injection)
builder.Services.AddScoped<KitapServisi>();
builder.Services.AddScoped<YazarServisi>();
builder.Services.AddScoped<KategoriServisi>();
builder.Services.AddScoped<YayineviServisi>();
builder.Services.AddScoped<UyeServisi>();
builder.Services.AddScoped<OduncServisi>();
builder.Services.AddScoped<RezervasyonServisi>();
builder.Services.AddScoped<YorumServisi>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// HTTP Ýstek Hattý (Middleware Pipeline)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();

app.MapControllers();

app.Run();