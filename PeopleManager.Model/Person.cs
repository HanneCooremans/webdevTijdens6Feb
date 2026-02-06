using System.ComponentModel.DataAnnotations;

namespace PeopleManager.Model
{
    public class Person
    {
        public int Id { get; set; }

        [Required]
        public required string FirstName { get; set; }

        [Required]
        public required string LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [Range(16, 99)]
        public int Age { get; set; }

        public int? FunctionId { get; set; }
        public Function? Function { get; set; }
    }
}
