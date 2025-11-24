# GadgetHub Project - Running Instructions

## **Prerequisites**
- .NET 8.0 SDK installed
- Visual Studio 2022 or later (recommended)

## **Running the Project**

### **1. Start the API First**
```bash
cd GadgetHub.API
dotnet run
```
The API will start on: `https://localhost:7250`

### **2. Start the Customer App**
```bash
cd GadgetHub.Customer
dotnet run
```
The Customer app will start on: `https://localhost:7054`

### **3. Start the Admin App**
```bash
cd GadgetHub.Admin
dotnet run
```
The Admin app will start on: `https://localhost:7055`

### **4. Start the Distributor App**
```bash
cd GadgetHub.Distributor
dotnet run
```
The Distributor app will start on: `https://localhost:7056`

## **Important Notes**

### **API Access**
- **Swagger UI**: `https://localhost:7250/swagger`
- **API Health Check**: `https://localhost:7250/api/products/health`

### **Customer App Features**
- **Cart Functionality**: Add products to cart, request quotations, or buy directly
- **Customer Creation**: Handles duplicate emails gracefully
- **API Connection**: Automatically tests API connection on page load

### **Troubleshooting**

#### **If you get "Customer already exists" error:**
- The system will automatically find the existing customer and continue
- If it fails, try using a different email address

#### **If Swagger UI shows 404:**
- Make sure the API is running on port 7250
- Access it at: `https://localhost:7250/swagger`

#### **If cart/quotations don't work:**
- Ensure the API is running first
- Check browser console for API connection errors
- The page will show an alert if API is not accessible

## **Testing the Cart Functionality**

1. **Add Products to Cart:**
   - Go to Products page
   - Click "Add to Cart" on any product

2. **Request Quotations:**
   - Go to Cart page
   - Click "Request Quotations"
   - Fill in customer details
   - Submit the form

3. **Buy Directly:**
   - Go to Cart page
   - Click "Buy Now"
   - Fill in customer details
   - Submit the form

## **Admin Dashboard**
- View all orders in the Orders section
- Send quotation requests to distributors
- Manage customers, products, and distributors

## **Distributor Portal**
- View quotation requests
- Submit quotes for customer orders
- Manage inventory and pricing 