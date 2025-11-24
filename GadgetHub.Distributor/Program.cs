using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add Entity Framework
builder.Services.AddDbContext<GadgetHubDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

app.UseSession();

app.UseAuthorization();

// Add authentication middleware
app.UseMiddleware<GadgetHub.Distributor.Middleware.AuthenticationMiddleware>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure database is created and seed sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GadgetHubDbContext>();

    // For development purposes, ensure the database schema is always up-to-date.
    // WARNING: EnsureDeleted will drop the existing database and all data. This is acceptable here
    // because we rely on seed data for local development. Remove this line and switch to EF migrations
    // for production scenarios.
    if (app.Environment.IsDevelopment())
    {
        // Drop and recreate the database to keep the schema in sync during development.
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

    // Seed demo orders and quotation requests if database is empty
    if (!context.Orders.Any())
    {
        var customer = context.Customers.FirstOrDefault(c => c.Email == "amika.fernando@example.com");
        var iphoneProduct = context.Products.FirstOrDefault(p => p.Name == "iPhone 15 Pro");
        var samsungProduct = context.Products.FirstOrDefault(p => p.Name == "Samsung Galaxy S24");
        var macbookProduct = context.Products.FirstOrDefault(p => p.Name == "MacBook Pro 14-inch");
        
        if (customer != null && iphoneProduct != null && samsungProduct != null && macbookProduct != null)
        {
            // Create demo order 1 - iPhone 15 Pro (Pending Quotation)
            var order1 = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                CustomerId = customer.Id,
                Status = OrderStatus.PendingQuotation,
                TotalAmount = iphoneProduct.BasePrice,
                OrderDate = DateTime.UtcNow.AddDays(-3),
                Notes = "Demo order for iPhone 15 Pro - quotation requested",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            };
            
            context.Orders.Add(order1);
            context.SaveChanges();

            // Create order item for order 1
            var orderItem1 = new OrderItem
            {
                OrderId = order1.Id,
                ProductId = iphoneProduct.Id,
                Quantity = 1,
                UnitPrice = iphoneProduct.BasePrice,
                TotalPrice = iphoneProduct.BasePrice,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            };
            
            context.OrderItems.Add(orderItem1);
            context.SaveChanges();

            // Create demo order 2 - Samsung Galaxy S24 (Pending Quotation)
            var order2 = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                CustomerId = customer.Id,
                Status = OrderStatus.PendingQuotation,
                TotalAmount = samsungProduct.BasePrice * 2,
                OrderDate = DateTime.UtcNow.AddDays(-2),
                Notes = "Demo order for 2x Samsung Galaxy S24 - quotation requested",
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            };
            
            context.Orders.Add(order2);
            context.SaveChanges();

            // Create order item for order 2
            var orderItem2 = new OrderItem
            {
                OrderId = order2.Id,
                ProductId = samsungProduct.Id,
                Quantity = 2,
                UnitPrice = samsungProduct.BasePrice,
                TotalPrice = samsungProduct.BasePrice * 2,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            };
            
            context.OrderItems.Add(orderItem2);
            context.SaveChanges();

            // Create demo order 3 - MacBook Pro (Pending Quotation)
            var order3 = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                CustomerId = customer.Id,
                Status = OrderStatus.PendingQuotation,
                TotalAmount = macbookProduct.BasePrice,
                OrderDate = DateTime.UtcNow.AddDays(-1),
                Notes = "Demo order for MacBook Pro 14-inch - quotation requested",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };
            
            context.Orders.Add(order3);
            context.SaveChanges();

            // Create order item for order 3
            var orderItem3 = new OrderItem
            {
                OrderId = order3.Id,
                ProductId = macbookProduct.Id,
                Quantity = 1,
                UnitPrice = macbookProduct.BasePrice,
                TotalPrice = macbookProduct.BasePrice,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            };
            
            context.OrderItems.Add(orderItem3);
            context.SaveChanges();

            // Create quotation requests for all distributors for each order
            var distributors = context.Distributors.Where(d => d.IsActive).ToList();
            
            foreach (var distributor in distributors)
            {
                // Quotation request for order 1 (iPhone)
                var quotationRequest1 = new QuotationRequest
                {
                    OrderId = order1.Id,
                    DistributorId = distributor.Id,
                    Status = QuotationStatus.Requested,
                    RequestDate = DateTime.UtcNow.AddDays(-2),
                    Notes = $"Quotation request for order {order1.OrderNumber} - iPhone 15 Pro",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                };
                
                context.QuotationRequests.Add(quotationRequest1);

                // Quotation request for order 2 (Samsung)
                var quotationRequest2 = new QuotationRequest
                {
                    OrderId = order2.Id,
                    DistributorId = distributor.Id,
                    Status = QuotationStatus.Requested,
                    RequestDate = DateTime.UtcNow.AddDays(-1),
                    Notes = $"Quotation request for order {order2.OrderNumber} - 2x Samsung Galaxy S24",
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                };
                
                context.QuotationRequests.Add(quotationRequest2);

                // Quotation request for order 3 (MacBook)
                var quotationRequest3 = new QuotationRequest
                {
                    OrderId = order3.Id,
                    DistributorId = distributor.Id,
                    Status = QuotationStatus.Requested,
                    RequestDate = DateTime.UtcNow,
                    Notes = $"Quotation request for order {order3.OrderNumber} - MacBook Pro 14-inch",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                
                context.QuotationRequests.Add(quotationRequest3);
            }
            
            context.SaveChanges();
        }
    }
}

app.Run();
