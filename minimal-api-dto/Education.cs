namespace minimal_api_dto;
public class Education
{
    public int Id { get; set; }
    public string? School { get; set; }
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public Person? Person { get; set; }
}