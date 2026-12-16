using GroceryStore.Git.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<OrderBoard>();

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();
app.Run();
