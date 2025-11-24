using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Entity Framework
builder.Services.AddDbContext<GadgetHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Services
builder.Services.AddScoped<GadgetHub.Shared.Services.INotificationService, GadgetHub.Shared.Services.NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure database is created and seed sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GadgetHubDbContext>();

    // Drop and recreate the database during development so schema stays in sync.
    if (app.Environment.IsDevelopment())
    {
        context.Database.EnsureDeleted();
    }
    context.Database.EnsureCreated();
    
    // Seed sample data if database is empty
    if (!context.Customers.Any())
    {
        // Add demo customer - Amika Fernando
        var customer = new Customer
        {
            FirstName = "Amika",
            LastName = "Fernando",
            Email = "amika.fernando@example.com",
            Phone = "+1234567890",
            Address = "123 Main Street",
            City = "New York",
            PostalCode = "10001",
            Country = "USA",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Customers.Add(customer);
        context.SaveChanges();
    }

    // Seed sample distributors if database is empty
    if (!context.Distributors.Any())
    {
        var distributors = new List<Distributor>
        {
            new Distributor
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
            new Distributor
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
            new Distributor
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
    }

    // Seed sample products if database is empty
    if (!context.Products.Any())
    {
        var products = new List<Product>
        {
            new Product
            {
                Name = "iPhone 15 Pro",
                Description = "Latest iPhone with advanced features including A17 Pro chip, titanium design, and pro camera system",
                Category = "Smartphones",
                Brand = "Apple",
                BasePrice = 999.99m,
                DistributorPrice = 899.99m,
                StockQuantity = 50,
                ImageUrl = "https://example.com/iphone15pro.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Samsung Galaxy S24",
                Description = "Premium Android smartphone with AI features and advanced camera system",
                Category = "Smartphones",
                Brand = "Samsung",
                BasePrice = 899.99m,
                DistributorPrice = 799.99m,
                StockQuantity = 30,
                ImageUrl = "https://example.com/galaxys24.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "MacBook Pro 14-inch",
                Description = "Professional laptop with M3 chip, 14-inch Liquid Retina XDR display",
                Category = "Laptops",
                Brand = "Apple",
                BasePrice = 1999.99m,
                DistributorPrice = 1799.99m,
                StockQuantity = 25,
                ImageUrl = "https://example.com/macbookpro.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        
        foreach (var product in products)
        {
            context.Products.Add(product);
        }
        context.SaveChanges();
    }

    // Seed demo orders if database is empty
    if (!context.Orders.Any())
    {
        var customer = context.Customers.FirstOrDefault(c => c.Email == "amika.fernando@example.com");
        var iphoneProduct = context.Products.FirstOrDefault(p => p.Name == "iPhone 15 Pro");
        
        if (customer != null && iphoneProduct != null)
        {
            // Create demo order for Amika Fernando
            var order = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                CustomerId = customer.Id,
                Status = OrderStatus.PendingQuotation,
                TotalAmount = iphoneProduct.BasePrice,
                OrderDate = DateTime.UtcNow.AddDays(-2),
                Notes = "Demo order for iPhone 15 Pro - quotation requested",
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            };
            
            context.Orders.Add(order);
            context.SaveChanges();

            // Create order item
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = iphoneProduct.Id,
                Quantity = 1,
                UnitPrice = iphoneProduct.BasePrice,
                TotalPrice = iphoneProduct.BasePrice,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            };
            
            context.OrderItems.Add(orderItem);
            context.SaveChanges();

            // Create quotation requests for all distributors
            var distributors = context.Distributors.Where(d => d.IsActive).ToList();
            foreach (var distributor in distributors)
            {
                var quotationRequest = new QuotationRequest
                {
                    OrderId = order.Id,
                    DistributorId = distributor.Id,
                    Status = QuotationStatus.Requested,
                    RequestDate = DateTime.UtcNow.AddDays(-1),
                    Notes = $"Quotation request for order {order.OrderNumber} - iPhone 15 Pro",
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                };
                
                context.QuotationRequests.Add(quotationRequest);
            }
            context.SaveChanges();

            // Create a second demo order (confirmed)
            var confirmedOrder = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                CustomerId = customer.Id,
                DistributorId = distributors.First().Id,
                Status = OrderStatus.Confirmed,
                TotalAmount = iphoneProduct.BasePrice * 2,
                OrderDate = DateTime.UtcNow.AddDays(-5),
                Notes = "Demo confirmed order for 2x iPhone 15 Pro",
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            };
            
            context.Orders.Add(confirmedOrder);
            context.SaveChanges();

            // Create order items for confirmed order
            var confirmedOrderItem = new OrderItem
            {
                OrderId = confirmedOrder.Id,
                ProductId = iphoneProduct.Id,
                Quantity = 2,
                UnitPrice = iphoneProduct.BasePrice,
                TotalPrice = iphoneProduct.BasePrice * 2,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            };
            
            context.OrderItems.Add(confirmedOrderItem);
            context.SaveChanges();
        }
    }
}

app.Run();
