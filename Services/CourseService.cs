/*using TmsApi.Entities;

public interface ICourseService
{
    Task<IReadOnlyList<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(string id);
    Task<Course> CreateAsync(Course course);
    Task<bool> DeleteAsync(string id);
}

public class CourseService : ICourseService
{
    private readonly Dictionary<string, Course> _store = new();
    private readonly ILogger<CourseService> _logger;

    public CourseService(ILogger<CourseService> logger)
    {
        _logger = logger;
        // Seed data — courses available for enrollment
    }
    public Task<IReadOnlyList<Course>> GetAllAsync()
    {
        IReadOnlyList<Course> all = _store.Values.ToList();
        return Task.FromResult(all);
    }

    public Task<Course?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var course);
        if (course is null)
            _logger.LogWarning("Course {CourseId} not found", id);
        return Task.FromResult(course);
    }

    public Task<Course> CreateAsync(Course course)
    {
        _store[course.Id] = course;
        _logger.LogInformation("Created course {CourseId} {CourseTitle}",
            course.Id, course.Title);
        return Task.FromResult(course);
    }

    public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);
        if (removed)
            _logger.LogInformation("Deleted course {CourseId}", id);
        else
            _logger.LogWarning("Delete failed course {CourseId} not found", id);
        return Task.FromResult(removed);
    }
}
*/