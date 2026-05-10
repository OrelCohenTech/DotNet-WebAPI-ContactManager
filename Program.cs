using MegaTec_Task.Data;
using MegaTec_Task.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// הוספת ה-DbContext (דרישה 17, 18)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// רישום ה-Service שלנו
builder.Services.AddScoped<PersonService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // עכשיו זה יעבוד אחרי שהתקנת את החבילה

var app = builder.Build();

// הגדרת Swagger לצורך בדיקות
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();