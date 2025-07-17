using Microsoft.AspNetCore.Mvc;
using AcdSupportManager.Business.Interfaces;
using System.Runtime.CompilerServices;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Business.DTOs;
namespace AcdSupportManager.Web.Controllers;
public class CustomersController : Controller
{


    private readonly ICustomerService _customerService;
    private readonly IDocumentFileService _documentFileService;
    public CustomersController(IDocumentFileService documentFileService, ICustomerService customerService)
    {


        _customerService = customerService;
        _documentFileService = documentFileService;
    }

    public async Task<IActionResult> Index(int? customerId)
    {
        var allCustomers = await _customerService.GetAllCustomersAsync();
        allCustomers = allCustomers.Where(c => c.IsActive).ToList();
        int selectedId = customerId ?? 0;

        IEnumerable<Customer> filteredCustomers;
        IEnumerable<DocumentFile> documentFiles;
        if (selectedId > 0)
        {
            // Sadece seçili müşterinin kartı ve dosyaları (aktif müşteri kontrolü)
            filteredCustomers = allCustomers.Where(c => c.Id == selectedId).ToList();
            if (filteredCustomers.Any())
                documentFiles = await _documentFileService.GetFilesByCustomerIdAsync(selectedId);
            else
                documentFiles = new List<DocumentFile>();
        }
        else
        {
            // Sadece aktif müşterilere ait tüm dosyalar
            filteredCustomers = allCustomers;
            var allFiles = await _documentFileService.GetAllFilesAsync();
            var activeCustomerIds = allCustomers.Select(c => c.Id).ToList();
            documentFiles = allFiles.Where(f => activeCustomerIds.Contains(f.CustomerId));
        }

        ViewBag.AllCustomers = allCustomers; // Dropdown için her zaman tüm aktif müşteriler
        ViewBag.Customers = filteredCustomers; // Kartlar için filtreli müşteri listesi
        ViewBag.SelectedCustomerId = selectedId;
        ViewBag.DocumentFiles = documentFiles;
        ViewBag.CanDelete = User.IsInRole("Admin");

        return View();
    }


    [HttpPost]
    public async Task<IActionResult> UploadFile(IFormFile file, int customerId)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Dosya seçilmedi." });
            }

            // File size validation (50MB limit)
            if (file.Length > 50 * 1024 * 1024)
            {
                return Json(new { success = false, message = "Dosya boyutu 50MB'dan büyük olamaz." });
            }

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".zip", ".rar" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return Json(new { success = false, message = "Desteklenmeyen dosya formatı." });
            }

            // Get current user ID (for now using 1, should get from authentication)
            var userId = 1; // TODO: Get from User.Identity

            // Upload file using service
            var fileId = await _documentFileService.UploadFileAsync(file, customerId, userId);

            return Json(new { success = true, message = "Dosya başarıyla yüklendi.", fileId = fileId });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Dosya yüklenirken bir hata oluştu: " + ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> DownloadFile(int fileId)
    {
        try
        {
            var fileResult = await _documentFileService.GetFileForDownloadAsync(fileId);
            if (fileResult == null)
                return NotFound("Dosya bulunamadı.");

            return File(fileResult.Value.Stream, fileResult.Value.ContentType, fileResult.Value.DownloadName);
        }
        catch (Exception ex)
        {
            return BadRequest("Dosya indirme hatası: " + ex.Message);
        }
    }


[HttpPost]
public async Task<IActionResult> DeleteFile(int fileId)
{
    try
    {
        var result = await _documentFileService.DeleteFileAsync(fileId);
        if (result)
        {
            return Json(new { success = true, message = "Dosya başarıyla silindi." });
        }
        else
        {
            return Json(new { success = false, message = "Dosya bulunamadı veya silinemedi." });
        }
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = "Silme sırasında hata oluştu: " + ex.Message });
    }
}

}
