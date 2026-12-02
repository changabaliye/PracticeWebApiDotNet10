using InterviewApi.Contracts;
using InterviewApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register your own services here.

builder.Services.AddScoped<IEmployee, EmployeeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add your custom middleware here.
app.UseAuthorization();
app.MapControllers();
app.Run();
