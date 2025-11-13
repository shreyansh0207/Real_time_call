namespace BackendSupportPortal.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;        // <-- Add this line
        public string PhoneNumber { get; set; } = string.Empty;
        // Add other properties as needed, with initialization or 'required'
    }
}