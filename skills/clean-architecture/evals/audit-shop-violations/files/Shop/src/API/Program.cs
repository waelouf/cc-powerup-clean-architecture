using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<ShopDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Shop")));
var app = builder.Build();
app.MapControllers();
app.Run();
