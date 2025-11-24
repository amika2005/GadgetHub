using System.Text;
using System.Text.Json;
using GadgetHub.Shared.DTOs;
using GadgetHub.Shared.Models;
using System.Net.Http;

namespace GadgetHub.Customer.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        // Products
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/products");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<ProductDto>>(json, _jsonOptions) ?? new List<ProductDto>();
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException($"Failed to connect to API: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Failed to parse API response: {ex.Message}", ex);
            }
        }

        public async Task<ProductDto?> GetProductAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/products/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ProductDto>(json, _jsonOptions);
            }
            return null;
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync("api/products/categories");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<string>>(json, _jsonOptions) ?? new List<string>();
        }

        public async Task<List<string>> GetBrandsAsync()
        {
            var response = await _httpClient.GetAsync("api/products/brands");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<string>>(json, _jsonOptions) ?? new List<string>();
        }

        // Customers
        public async Task<CustomerDto?> CreateCustomerAsync(CreateCustomerDto createCustomerDto)
        {
            try
            {
                var json = JsonSerializer.Serialize(createCustomerDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/customers", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<CustomerDto>(responseJson, _jsonOptions);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"API returned {response.StatusCode}: {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException($"Failed to create customer: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Failed to parse customer response: {ex.Message}", ex);
            }
        }

        public async Task<CustomerDto?> GetCustomerAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/customers/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<CustomerDto>(json, _jsonOptions);
            }
            return null;
        }

        public async Task<List<CustomerDto>> SearchCustomersAsync(string query)
        {
            var response = await _httpClient.GetAsync($"api/customers/search?query={Uri.EscapeDataString(query)}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<CustomerDto>>(json, _jsonOptions) ?? new List<CustomerDto>();
            }
            return new List<CustomerDto>();
        }

        // Orders
        public async Task<OrderDto?> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            try
            {
                var json = JsonSerializer.Serialize(createOrderDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/orders", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<OrderDto>(responseJson, _jsonOptions);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"API returned {response.StatusCode}: {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException($"Failed to create order: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Failed to parse order response: {ex.Message}", ex);
            }
        }

        public async Task<OrderDto?> GetOrderAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/orders/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<OrderDto>(json, _jsonOptions);
            }
            return null;
        }

        public async Task<List<OrderSummaryDto>> GetCustomerOrdersAsync(int customerId)
        {
            var response = await _httpClient.GetAsync($"api/orders/customer/{customerId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<OrderSummaryDto>>(json, _jsonOptions) ?? new List<OrderSummaryDto>();
            }
            return new List<OrderSummaryDto>();
        }

        // Quotations
        public async Task<bool> RequestQuotationsAsync(CreateQuotationRequestDto requestDto)
        {
            try
            {
                var json = JsonSerializer.Serialize(requestDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/quotations/request", content);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"API returned {response.StatusCode}: {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException($"Failed to request quotations: {ex.Message}", ex);
            }
        }

        public async Task<QuotationComparisonDto?> GetQuotationComparisonAsync(int orderId)
        {
            var response = await _httpClient.GetAsync($"api/quotations/order/{orderId}/compare");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<QuotationComparisonDto>(json, _jsonOptions);
            }
            return null;
        }

        public async Task<bool> AcceptQuotationAsync(int quotationId)
        {
            var response = await _httpClient.PostAsync($"api/quotations/{quotationId}/accept", null);
            return response.IsSuccessStatusCode;
        }

        // Distributors
        public async Task<List<DistributorDto>> GetDistributorsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/distributors");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<DistributorDto>>(json, _jsonOptions) ?? new List<DistributorDto>();
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException($"Failed to get distributors: {ex.Message}", ex);
            }
        }

        // Health check
        public async Task<bool> IsApiHealthyAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/products/health");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}