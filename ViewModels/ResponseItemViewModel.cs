namespace Internet_1.ViewModels;

public class ResponseItemViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public int AnswerCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
