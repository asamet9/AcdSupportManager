using AcdSupportManager.Core.Entities;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync(); // Tüm projeleri getirir

    Task<IEnumerable<Project>> GetActiveProjectsAsync(); // Sadece aktif projeleri getirir

    Task<Project?> GetProjectByIdAsync(int id); // Belirli ID'ye sahip projeyi getirir

    Task<Project?> GetProjectByNameAsync(string name); // Belirli ada sahip projeyi getirir

    Task<IEnumerable<Project>> GetUserProjectsAsync(int userId); // Belirli kullanýcýya ait projeleri getirir

    Task<Project> CreateProjectAsync(Project project); // Yeni bir proje oluþturur

    Task<bool> UpdateProjectAsync(Project project); // Var olan bir projeyi günceller

    Task<bool> DeleteProjectAsync(int id); // Projeyi siler (veya pasif yapar)

    Task<bool> ProjectExistsAsync(string name); // Verilen ada sahip bir proje var mý kontrol eder

    Task<int> GetProjectFileCountAsync(int projectId); // Projeye ait dosya sayýsýný getirir

    Task<long> GetProjectTotalFileSizeAsync(int projectId); // Projeye ait dosyalarýn toplam boyutunu getirir
}
