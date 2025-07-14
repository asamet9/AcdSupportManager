 using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;


public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync();
    // Tüm müşterileri listeler.

    Task<Customer?> GetByIdAsync(int id);
    // Belirli bir müşteriyi ID'sine göre getirir.

    Task<Customer?> GetByCompanyAsync(string company);
    // Belirli bir müşteriyi şirket adına göre getirir.

    Task<int> CreateAsync(Customer customer);
    // Yeni bir müşteri oluşturur ve oluşturulan müşterinin ID'sini döner.

    Task<bool> UpdateAsync(Customer customer);
    // Mevcut bir müşterinin bilgilerini günceller.

    Task<bool> DeleteAsync(int id);
    // Müşteriyi ID'ye göre siler.


    Task<bool> IsNameAvailableAsync(string Cname, int? excludeCustomerId = null);
    // ismin başka bir müşteri tarafından kullanılıp kullanılmadığını kontrol eder (güncelleme durumunda belirli ID'yi hariç tutabilir).


}


   
   





