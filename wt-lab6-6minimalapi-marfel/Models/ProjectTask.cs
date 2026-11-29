namespace wt_lab6_6minimalapi_marfel.Models;

public class ProjectTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Assignee { get; set; } = "";
    public string Priority { get; set; } = "";
    public bool IsCompleted { get; set; }
}