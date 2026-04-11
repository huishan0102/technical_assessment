using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options=>options.UseInMemoryDatabase("HotelDb"));
builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Rooms.AddRange(
        new Room {Name="101", Type="Single", IsAvailable=true},
        new Room {Name="102", Type="Double", IsAvailable=true},
        new Room {Name="201", Type="Suite", IsAvailable=true}
    );

    db.SaveChanges();
}

app.Run("http://localhost:5275");







