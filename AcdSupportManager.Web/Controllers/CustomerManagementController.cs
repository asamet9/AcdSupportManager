using Microsoft.AspNetCore.Mvc;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Web.Controllers;

public class CustomerManagementController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomerManagementController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // Müşteri listesi
    public async Task<IActionResult> Index()
    {
        var customers = await _customerService.GetAllCustomersAsync();
        return View(customers);
    }

    // Yeni müşteri ekleme (GET)
    public IActionResult Create()
    {
        return View();
    }

    // Yeni müşteri ekleme (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (!ModelState.IsValid)
            return View(customer);

        customer.CreatedAt = DateTime.Now;
        customer.IsActive = true;
        await _customerService.CreateCustomerAsync(customer);
        TempData["SuccessMessage"] = "Müşteri başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // Müşteri düzenleme (GET)
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);
        if (customer == null)
        {
            TempData["ErrorMessage"] = "Müşteri bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }

    // Müşteri düzenleme (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Customer customer)
    {
        if (!ModelState.IsValid)
            return View(customer);

        var result = await _customerService.UpdateCustomerAsync(customer);
        if (result)
        {
            TempData["SuccessMessage"] = "Müşteri başarıyla güncellendi.";
        }
        else
        {
            TempData["ErrorMessage"] = "Güncelleme sırasında hata oluştu.";
        }
        return RedirectToAction(nameof(Index));
    }

    // Müşteri pasifleştirme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);
        if (customer == null)
        {
            TempData["ErrorMessage"] = "Müşteri bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        customer.IsActive = false;
        await _customerService.UpdateCustomerAsync(customer);
        TempData["SuccessMessage"] = "Müşteri pasifleştirildi.";
        return RedirectToAction(nameof(Index));
    }

    // Müşteri aktifleştirme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);
        if (customer == null)
        {
            TempData["ErrorMessage"] = "Müşteri bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        customer.IsActive = true;
        await _customerService.UpdateCustomerAsync(customer);
        TempData["SuccessMessage"] = "Müşteri aktifleştirildi.";
        return RedirectToAction(nameof(Index));
    }
}
