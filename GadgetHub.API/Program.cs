using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Entity Framework
builder.Services.AddDbContext<GadgetHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "GadgetHub API", 
        Version = "v1",
        Description = "A comprehensive API for managing GadgetHub e-commerce platform",
        Contact = new OpenApiContact
        {
            Name = "GadgetHub Team",
            Email = "api@gadgethub.com"
        }
    });
    
    // Add XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GadgetHub API V1");
        c.RoutePrefix = "swagger"; // Set Swagger UI at /swagger
        c.DocumentTitle = "GadgetHub API Documentation";
        c.DefaultModelsExpandDepth(-1); // Hide schemas section
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Ensure database is created and seed sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GadgetHubDbContext>();

    // Drop and recreate the database during development to keep the schema consistent.
    if (app.Environment.IsDevelopment())
    {
        context.Database.EnsureDeleted();
    }
    context.Database.EnsureCreated();
    
    // Seed sample data if database is empty
    if (!context.Customers.Any())
    {
        // Add sample customer
        var customer = new GadgetHub.Shared.Models.Customer
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Phone = "+1234567890",
            Address = "123 Main St",
            City = "New York",
            PostalCode = "10001",
            Country = "USA",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Customers.Add(customer);
        
        // Add sample product
        var product = new GadgetHub.Shared.Models.Product
        {
            Name = "iPhone 15 Pro",
            Description = "Latest iPhone with advanced features",
            Category = "Smartphones",
            Brand = "Apple",
            BasePrice = 999.99m,
            DistributorPrice = 899.99m,
            StockQuantity = 50,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Products.Add(product);
        
        // Add sample distributors
        var distributors = new List<GadgetHub.Shared.Models.Distributor>
        {
            new GadgetHub.Shared.Models.Distributor
            {
                Name = "TechWorld",
                Email = "tech@techworld.com",
                Phone = "+1234567890",
                Address = "123 Tech Street",
                City = "San Francisco",
                PostalCode = "94105",
                Country = "USA",
                ContactPerson = "John Tech",
                Password = "tech123",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new GadgetHub.Shared.Models.Distributor
            {
                Name = "ElectroCom",
                Email = "info@electrocom.com",
                Phone = "+1987654321",
                Address = "456 Electronics Blvd",
                City = "New York",
                PostalCode = "10001",
                Country = "USA",
                ContactPerson = "Sarah Electro",
                Password = "electro123",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new GadgetHub.Shared.Models.Distributor
            {
                Name = "Gadget Central",
                Email = "sales@gadgetcentral.com",
                Phone = "+1555123456",
                Address = "789 Gadget Avenue",
                City = "Los Angeles",
                PostalCode = "90210",
                Country = "USA",
                ContactPerson = "Mike Gadget",
                Password = "gadget123",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        
        foreach (var distributor in distributors)
        {
            context.Distributors.Add(distributor);
        }
        
        context.SaveChanges();
        
        // Add sample order
        var order = new GadgetHub.Shared.Models.Order
        {
            OrderNumber = "ORD-20250101-0001",
            CustomerId = customer.Id,
            Status = GadgetHub.Shared.Models.OrderStatus.PendingQuotation,
            TotalAmount = 999.99m,
            Notes = "Sample quotation request",
            OrderDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Orders.Add(order);
        context.SaveChanges();
        
        // Add order item
        var orderItem = new GadgetHub.Shared.Models.OrderItem
        {
            OrderId = order.Id,
            ProductId = product.Id,
            Quantity = 1,
            UnitPrice = 999.99m,
            TotalPrice = 999.99m,
            CreatedAt = DateTime.UtcNow
        };
        context.OrderItems.Add(orderItem);
        context.SaveChanges();
    }
}

app.Run();
