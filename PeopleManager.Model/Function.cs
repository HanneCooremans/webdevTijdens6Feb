using System.ComponentModel.DataAnnotations;

namespace PeopleManager.Model
{
    public class Function
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public ICollection<Person> People { get; set; } = new List<Person>();
    }
}
