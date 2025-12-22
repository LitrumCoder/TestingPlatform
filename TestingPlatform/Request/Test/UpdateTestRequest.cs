using TestingPlatform.Domain.Enums;

namespace practice.Requests.Test;

public class UpdateTestRequest
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsRepeatable { get; set; }
    public TestType Type { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public DateTimeOffset Deadline { get; set; }
    public int? DurationMinutes { get; set; }
    public int? PassingScore { get; set; }
    public int? MaxAttempts { get; set; }

    public List<int> Students { get; set; } = new List<int>();
    public List<int> Projects { get; set; } = new List<int>();
    public List<int> Courses { get; set; } = new List<int>();
    public List<int> Groups { get; set; } = new List<int>();
    public List<int> Directions { get; set; } = new List<int>();
}