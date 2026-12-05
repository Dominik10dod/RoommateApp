using Microsoft.EntityFrameworkCore;
using Radzen;
using RoommateApp.Bll.Services;
using RoommateApp.Db.Context;
using RoommateApp.Web.Components;
using RoommateApp.Web.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddRadzenComponents();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentityCore<RoommateApp.Db.Entities.User>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<Microsoft.AspNetCore.Identity.IdentityRole<int>>()
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ChoreService>();
builder.Services.AddScoped<ApartmentService>();
builder.Services.AddHostedService<RoommateApp.Web.ChoreCleanupBackgroundService>();

builder.Services.AddHttpClient();
builder.Services.AddScoped<RoommateApp.Web.Client.UsersClient>(sp =>
{
    var httpClient = sp.GetRequiredService<HttpClient>();
    return new RoommateApp.Web.Client.UsersClient(httpClient)
    {
        ReadResponseAsString = true
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "RoommateApp API";
    config.Version = "v1";
});

builder.Services.AddSignalR();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.UserApartments.Any())
    {
        var defaultApartment = db.Apartments.FirstOrDefault();
        if (defaultApartment == null)
        {
            defaultApartment = new RoommateApp.Db.Entities.Apartment
            {
                Name = "Budapesti Lakás",
                RewardThreshold = 5000,
                ResetSchedule = "Sunday 12:00 AM",
                InviteCode = "APT4B-8X92"
            };
            db.Apartments.Add(defaultApartment);
            db.SaveChanges();
        }

        var existingUsers = db.Users.ToList();
        foreach (var u in existingUsers)
        {
            db.UserApartments.Add(new RoommateApp.Db.Entities.UserApartment
            {
                UserId = u.Id,
                ApartmentId = defaultApartment.Id,
                IsAdmin = (u.Id == 1 || u.Email.Contains("dodo") || u.Name.Contains("Dominik"))
            });
        }
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseOpenApi();
    app.UseSwaggerUi();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapControllers();
app.MapHub<ChoreHub>("/chorehub");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(RoommateApp.Web.Client._Imports).Assembly);

app.Run();