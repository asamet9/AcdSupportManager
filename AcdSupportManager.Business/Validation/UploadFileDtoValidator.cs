using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Business.Validation;

public class UploadFileDtoValidator
{
    private readonly long _maxFileSizeInBytes = 100 * 1024 * 1024; // 100 MB
    private readonly string[] _allowedExtensions = { ".zip", ".exe", ".msi", ".dll", ".pdf", ".txt", ".log", ".xml", ".config", ".sql" };

    public ValidationResult Validate(UploadFileDto uploadFileDto)
    {
        var result = new ValidationResult();

        // Check if file is provided
        if (uploadFileDto.File == null)
        {
            result.AddError("File", "File is required.");
            return result;
        }

        // Check file size
        if (uploadFileDto.File.Length == 0)
        {
            result.AddError("File", "File cannot be empty.");
        }

        if (uploadFileDto.File.Length > _maxFileSizeInBytes)
        {
            result.AddError("File", $"File size cannot exceed {_maxFileSizeInBytes / (1024 * 1024)} MB.");
        }

        // Check file extension
        var fileExtension = Path.GetExtension(uploadFileDto.File.FileName);
        if (string.IsNullOrEmpty(fileExtension) || !_allowedExtensions.Contains(fileExtension.ToLowerInvariant()))
        {
            result.AddError("File", $"File type '{fileExtension}' is not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}");
        }

        // Check project ID
        if (uploadFileDto.ProjectId <= 0)
        {
            result.AddError("ProjectId", "Valid project must be selected.");
        }

        // Check version
        if (string.IsNullOrWhiteSpace(uploadFileDto.Version))
        {
            result.AddError("Version", "Version is required.");
        }
        else if (uploadFileDto.Version.Length > 50)
        {
            result.AddError("Version", "Version cannot exceed 50 characters.");
        }

        // Check notes length
        if (!string.IsNullOrEmpty(uploadFileDto.Notes) && uploadFileDto.Notes.Length > 2000)
        {
            result.AddError("Notes", "Notes cannot exceed 2000 characters.");
        }

        return result;
    }
}

public class ValidationResult
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public bool IsValid => !_errors.Any();
    public IReadOnlyDictionary<string, List<string>> Errors => _errors;

    public void AddError(string field, string message)
    {
        if (!_errors.ContainsKey(field))
        {
            _errors[field] = new List<string>();
        }
        _errors[field].Add(message);
    }

    public List<string> GetErrors(string field)
    {
        return _errors.TryGetValue(field, out var errors) ? errors : new List<string>();
    }

    public List<string> GetAllErrors()
    {
        return _errors.SelectMany(kvp => kvp.Value).ToList();
    }
} 