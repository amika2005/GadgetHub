# Quotation Workflow Test Guide

## **Complete Quotation Workflow**

### **Step 1: Customer Requests Quotation**
1. Start the Customer app: `https://localhost:7054`
2. Go to Products page
3. Add a product to cart
4. Go to Cart page
5. Click "Request Quotations"
6. Fill in customer details and submit
7. **Result**: Order is created with `PendingQuotation` status

### **Step 2: Admin Sends Quotation Request to Distributors**
1. Start the Admin app: `https://localhost:7055`
2. Go to Orders section
3. Find the order with `PendingQuotation` status
4. Click "Details" on the order
5. Click "Send to Distributors" button
6. **Result**: QuotationRequest entries are created for each distributor

### **Step 3: Distributor Receives Quotation Request**
1. Start the Distributor app: `https://localhost:7056`
2. Go to Quotations section
3. **Result**: Quotation request appears in "Quotation Requests" table

### **Step 4: Distributor Creates Quotation**
1. In Distributor app, click "Create Quote" on the quotation request
2. Review order details and items
3. Add quotation notes if needed
4. Click "Submit Quotation"
5. **Result**: Quotation is created and appears in "My Quotations" table

## **Database Tables Involved**

### **Orders Table**
- Contains customer orders with status `PendingQuotation`
- Updated to `QuotationSent` when admin sends to distributors

### **QuotationRequests Table**
- Created when admin sends quotation requests
- Links orders to distributors
- Status: `Requested` → `Submitted`

### **Quotations Table**
- Created when distributor submits quotation
- Contains quotation details and pricing

### **QuotationItems Table**
- Contains individual items in each quotation
- Links to products and quantities

## **Status Flow**

### **Order Status Flow:**
1. `PendingQuotation` - Customer requests quotation
2. `QuotationSent` - Admin sends to distributors

### **QuotationRequest Status Flow:**
1. `Requested` - Admin sends quotation request
2. `Submitted` - Distributor creates quotation

### **Quotation Status Flow:**
1. `Pending` - Quotation created by distributor
2. `Accepted` - Customer accepts quotation
3. `Rejected` - Customer rejects quotation

## **Testing Checklist**

- [ ] Customer can request quotations
- [ ] Admin can see pending quotation orders
- [ ] Admin can send quotation requests to distributors
- [ ] Distributor can see quotation requests
- [ ] Distributor can create quotations
- [ ] Quotation status updates correctly
- [ ] All database relationships work properly

## **Troubleshooting**

### **If quotation requests don't appear:**
- Check that QuotationRequest entries exist in database
- Verify distributor is active
- Check QuotationStatus values

### **If admin can't send to distributors:**
- Ensure distributors exist in database
- Check order status is `PendingQuotation`
- Verify database relationships

### **If distributor can't create quotations:**
- Check QuotationRequest exists for the distributor
- Verify order and order items exist
- Check database permissions 