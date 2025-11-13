public class Call
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty; // Added property
    public string Description { get; set; } = string.Empty; // Added property

    public string CallerId { get; set; } = string.Empty; // Initialized to avoid CS8618
    public string Notes { get; set; } = string.Empty;    // Initialized to avoid CS8618
}