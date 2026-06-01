using Microsoft.OpenApi.Models;
using PickleonProjectSolution.Busineesslayer;
using PickleonProjectSolution.Supabase;
using PickleonProjectSolution.Post.Repository;
using PickleonProjectSolution.Hubs;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Configure Listening Address
builder.WebHost.UseUrls("http://0.0.0.0:7296");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddHttpClient();

// Add SignalR Service
builder.Services.AddSignalR();

// Supabase Configuration
await SupabaseConfiguration.AddSupabaseClient(
    builder.Services,
    builder.Configuration
);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Pickleon API",
        Version = "v1",
        Description = "Pickleon Backend API"
    });
});

// Dependency Injection
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<UserProfileImageService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IUploadService, UploadService>();
builder.Services.AddScoped<PickleonProjectSolution.User.Repository.IUserRepository, PickleonProjectSolution.User.Repository.UserRepository>();
builder.Services.AddScoped<PickleonProjectSolution.Busineesslayer.IUserSearchService, PickleonProjectSolution.Busineesslayer.UserSearchService>();
builder.Services.AddScoped<PickleonProjectSolution.Busineesslayer.INotificationService, PickleonProjectSolution.Busineesslayer.NotificationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Pickleon API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAll");

// ── NEW: Serve static files from wwwroot/uploads ────────────────
var uploadPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads");
if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

app.UseStaticFiles(); // Serves from wwwroot by default

app.UseAuthorization();
app.MapControllers();

// Map SignalR Hub
app.MapHub<NotificationHub>("/notificationHub");

app.Run();