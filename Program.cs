using QuickChat.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationInsightsTelemetry();

builder.Logging.AddApplicationInsights();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSignalR()
    .AddAzureSignalR()
    .AddHubOptions<ChatHub>(options =>
    {
        // Increase max size (bytes). Default = 32 KB
        options.MaximumReceiveMessageSize = 1024 * 1024; // 1 MB
    });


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
    pattern: "{controller=Chat}/{action=Index}/{id?}")
    .WithStaticAssets();

// Map the Hub; clients will negotiate automatically with the server and Azure SignalR Service
app.MapHub<ChatHub>("/chat");

app.Run();
