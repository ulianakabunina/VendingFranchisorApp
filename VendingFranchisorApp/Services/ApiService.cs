using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using VendingFranchisorApp.Models;

namespace VendingFranchisorApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BASE_URL = "http://localhost:8086/api/v1";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<VendingMachine>> GetVendingMachinesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BASE_URL}/VendingMachines");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<VendingMachine>>(json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                return new List<VendingMachine>();
            }
        }

        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BASE_URL}/Users");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<User>>(json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                return new List<User>();
            }
        }

        public async Task<List<Sale>> GetSalesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BASE_URL}/Sales");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Sale>>(json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                return new List<Sale>();
            }
        }
    }
}