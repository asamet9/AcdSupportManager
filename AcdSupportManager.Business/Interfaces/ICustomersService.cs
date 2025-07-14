using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Business.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllCustomersAsync();             // Tüm müşterileri getir
    Task<Customer?> GetCustomerByIdAsync(int id);                   // Id ile müşteri getir
    Task<Customer?> GetCustomerByNameAsync(string name);            // İsim ile müşteri getir
    Task<int> CreateCustomerAsync(Customer customer);                // Yeni müşteri oluştur
    Task<bool> UpdateCustomerAsync(Customer customer);              // Var olan müşteriyi güncelle
    Task<bool> DeleteCustomerAsync(int id);                         // Müşteri sil
    Task<bool> IsCustomerNameAvailableAsync(string name, int? excludeId = null); // İsmin kullanılabilirliği kontrolü
}