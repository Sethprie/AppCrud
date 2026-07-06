namespace AppCrud.Models
{
    public class Employee
    {
        public int IdEmployee { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateOnly ContractStartDate { get; set; }
        public bool Active { get; set; }
    }
}
