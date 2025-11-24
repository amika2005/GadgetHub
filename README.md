# GadgetHub - Complete E-commerce Platform

[![GitHub stars](https://img.shields.io/github/stars/amika2005/GadgetHub?style=social)](https://github.com/amika2005/GadgetHub/stargazers)
[![GitHub forks](https://img.shields.io/github/forks/amika2005/GadgetHub?style=social)](https://github.com/amika2005/GadgetHub/network)
[![GitHub issues](https://img.shields.io/github/issues/amika2005/GadgetHub)](https://github.com/amika2005/GadgetHub/issues)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A comprehensive e-commerce platform built with ASP.NET Core that connects customers, distributors, and administrators through a modern web interface.

## 🌐 Repository

**GitHub URL**: https://github.com/amika2005/GadgetHub

## 🚀 Features

### Customer Portal
- **Modern Gray Theme**: Elegant gray color scheme with improved UI/UX
- **Product Browsing**: Browse and search through available gadgets
- **Shopping Cart**: Add items to cart and manage orders
- **Responsive Design**: Mobile-friendly interface
- **Real-time Updates**: Dynamic cart count and status updates

### Admin Dashboard
- **Comprehensive Dashboard**: Overview of customers, distributors, products, and orders
- **Statistics Cards**: Visual representation of key metrics
- **Recent Orders**: Track latest order activities
- **Top Products**: Monitor popular products
- **Quick Actions**: Easy access to common admin tasks
- **Modern UI**: Clean, professional admin interface

### Distributor Portal
- **Business Dashboard**: Revenue tracking and order management
- **Product Management**: Add and manage product inventory
- **Order Tracking**: Monitor order status and customer details
- **Analytics**: Business insights and performance metrics
- **Professional Interface**: Business-focused design

### API Layer
- **RESTful API**: Complete CRUD operations for all entities
- **Swagger Documentation**: Interactive API documentation
- **Entity Framework**: Robust data access layer
- **CORS Support**: Cross-origin resource sharing enabled

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 8.0
- **Database**: SQL Server with Entity Framework Core
- **Frontend**: Bootstrap 5, Font Awesome 6
- **API Documentation**: Swagger/OpenAPI
- **Architecture**: Multi-project solution with shared models

## 📁 Project Structure

```
GadgetHub/
├── GadgetHub.API/          # REST API endpoints
├── GadgetHub.Admin/        # Admin dashboard
├── GadgetHub.Customer/     # Customer-facing portal
├── GadgetHub.Distributor/  # Distributor portal
└── GadgetHub.Shared/       # Shared models and data access
```

## 🎨 UI Improvements

### Customer Portal (Gray Theme)
- **Color Scheme**: Modern gray gradient design
- **Typography**: Clean, readable fonts
- **Animations**: Smooth hover effects and transitions
- **Responsive**: Mobile-first design approach
- **Icons**: Font Awesome integration throughout

### Admin Dashboard
- **Professional Design**: Dark theme with accent colors
- **Statistics Cards**: Color-coded metrics display
- **Data Tables**: Sortable and filterable order lists
- **Quick Actions**: Large, accessible action buttons
- **Navigation**: Intuitive admin menu structure

### Distributor Portal
- **Business Focus**: Revenue and order-centric design
- **Green Theme**: Success-oriented color scheme
- **Product Cards**: Detailed product information display
- **Revenue Charts**: Visual business metrics
- **Professional Layout**: Clean, business-ready interface

## 🔧 Setup Instructions

1. **Prerequisites**
   - .NET 8.0 SDK
   - SQL Server (LocalDB or full instance)
   - Visual Studio 2022 or VS Code

2. **Database Setup**
   ```bash
   # Update connection string in appsettings.json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GadgetHubDb;Trusted_Connection=true;MultipleActiveResultSets=true"
   ```

3. **Run the Application**
   ```bash
   # Restore packages
   dotnet restore
   
   # Build the solution
   dotnet build
   
   # Run API (for Swagger documentation)
   cd GadgetHub.API
   dotnet run
   
   # Run Admin Portal
   cd GadgetHub.Admin
   dotnet run
   
   # Run Customer Portal
   cd GadgetHub.Customer
   dotnet run
   
   # Run Distributor Portal
   cd GadgetHub.Distributor
   dotnet run
   ```

## 🌐 Access Points

- **API Documentation**: `https://localhost:7001` (Swagger UI)
- **Admin Portal**: `https://localhost:7002`
- **Customer Portal**: `https://localhost:7003`
- **Distributor Portal**: `https://localhost:7004`

## 📊 Key Features by Portal

### Customer Portal
- Product browsing and search
- Shopping cart functionality
- Order placement and tracking
- User account management
- Responsive mobile design

### Admin Portal
- Customer management
- Distributor oversight
- Product catalog management
- Order monitoring and processing
- System analytics and reports

### Distributor Portal
- Product inventory management
- Order fulfillment
- Revenue tracking
- Customer order processing
- Business analytics

### API Layer
- RESTful endpoints for all entities
- Comprehensive CRUD operations
- Search and filtering capabilities
- Data validation and error handling
- Swagger documentation

## 🎯 Recent Improvements

### UI/UX Enhancements
- ✅ Modern gray theme for customer portal
- ✅ Professional admin dashboard with statistics
- ✅ Business-focused distributor interface
- ✅ Responsive design across all portals
- ✅ Font Awesome icons integration
- ✅ Smooth animations and transitions

### Technical Improvements
- ✅ Fixed Swagger UI configuration
- ✅ Added Entity Framework dependencies
- ✅ Enhanced data models with computed properties
- ✅ Improved error handling and validation
- ✅ CORS configuration for API access
- ✅ Database context integration

### Dashboard Features
- ✅ Real-time statistics display
- ✅ Recent orders tracking
- ✅ Top products monitoring
- ✅ Quick action buttons
- ✅ Professional color schemes
- ✅ Interactive data tables

## 🔮 Future Enhancements

- [ ] Real-time notifications
- [ ] Advanced search and filtering
- [ ] Payment gateway integration
- [ ] Email notifications
- [ ] Advanced analytics and reporting
- [ ] Multi-language support
- [ ] Mobile app development
- [ ] Third-party integrations

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📞 Support

For support and questions, please contact the development team or create an issue in the repository.
