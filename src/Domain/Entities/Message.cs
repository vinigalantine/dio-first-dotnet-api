namespace DioFirstDotnetApi.Domain.Entities;

public class Message(int id, string content)
{
    public int Id { get; set; } = id;
    public string Content { get; set; } = content;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
