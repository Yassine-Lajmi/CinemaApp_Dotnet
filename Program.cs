using Microsoft.EntityFrameworkCore;
using TP2_EFCore.Data;
using TP2_EFCore.Services;
using MongoDB.Driver;
using TP2_EFCore.Repositories;
using Microsoft.AspNetCore.Identity;
using TP2_EFCore.Models;

var builder = WebApplication.CreateBuilder(args);

/*test secret providers
var config = (IConfigurationRoot)builder.Configuration;

string[] keys =
{
    "MongoDb:ConnectionString",
    "MongoDb:Database",
    "Admin:Email",
    "Admin:Password"
};

foreach (var key in keys)
{
    var provider = config.Providers
        .Reverse()
        .FirstOrDefault(p => p.TryGet(key, out _));

    Console.WriteLine(
        $"{key} : fourni par {provider?.ToString() ?? "Aucune source"}"
    );
}
//Fin test*/

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("RentalConnection")));

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IdentityConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppIdentityDbContext>();

//Config mot de passe
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
});

builder.Services.AddRazorPages();

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var connectionString =
        builder.Configuration["MongoDb:ConnectionString"];

    return new MongoClient(connectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();

    var databaseName = builder.Configuration["MongoDb:Database"];

    return client.GetDatabase(databaseName);
});

builder.Services.AddScoped<ReviewService>();

builder.Services.AddScoped(
    typeof(IGenericRepository<,>),
    typeof(GenericRepository<,>)
);

builder.Services.AddScoped<IMovieRepository, MovieRepository>();

builder.Services.AddScoped<IRentalRepository, RentalRepository>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<RentalService>();

builder.Services.AddScoped<IRentalService>(
    sp => sp.GetRequiredService<RentalService>()
);
 
builder.Services.AddScoped<IMovieService, MovieService>();

builder.Services.AddScoped<IGenreService, GenreService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    await IdentitySeeder.SeedAsync(
        services,
        app.Configuration);
}

/*Afficher SQL
using (var scope = app.Services.CreateScope())
{
    var movieService = scope.ServiceProvider
        .GetRequiredService<IMovieService>();

    var sql = movieService.GetAvailableMoviesSql(3, 1, 5);

    Console.WriteLine("SQL GENERATED:");
    Console.WriteLine(sql);
}*/

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
