using practice.Responses.Course;
using practice.Responses.Direction;
using practice.Responses.Project;

namespace practice.Responses.Test;

public class TestResponse
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsRepeatable { get; set; }
    public int Type { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public DateTimeOffset Deadline { get; set; }
    public int? DurationMinutes { get; set; }
    public bool IsPublic { get; set; }
    public int? PassingScore { get; set; }
    public int? MaxAttempts { get; set; }

    public List<StudentResponse> Students { get; set; } = new List<StudentResponse>();
    public List<ProjectResponse> Projects { get; set; } = new List<ProjectResponse>();
    public List<CourseResponse> Courses { get; set; } = new List<CourseResponse>();
    public List<GroupResponse> Groups { get; set; } = new List<GroupResponse>();
    public List<DirectionResponse> Directions { get; set; } = new List<DirectionResponse>();
}