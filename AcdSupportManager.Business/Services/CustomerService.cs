using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;

namespace AcdSupportManager.Business.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

     Task<IEnumerable<Customer>> ICustomerService.GetAllCustomersAsync()
    {      
        return  _customerRepository.GetAllAsync();
    }

     Task<Customer?> ICustomerService.GetCustomerByIdAsync(int id)
    {      
        return  _customerRepository.GetByIdAsync(id);
    }

    Task<int> ICustomerService.CreateCustomerAsync(Customer customer)
    {        
        return _customerRepository.CreateAsync(customer);
    }

    Task<bool> ICustomerService.UpdateCustomerAsync(Customer customer)
    {      
        return _customerRepository.UpdateAsync(customer);
    }

    Task<bool> ICustomerService.DeleteCustomerAsync(int id)
    {        
        return _customerRepository.DeleteAsync(id);
    }

    Task<Customer?> ICustomerService.GetCustomerByNameAsync(string name)
    {  
        return _customerRepository.GetByCompanyAsync(name);
    }

    Task<bool> ICustomerService.IsCustomerNameAvailableAsync(string name, int? excludeId)
    {
        return _customerRepository.IsNameAvailableAsync(name, excludeId);
    }
}
