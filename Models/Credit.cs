using System.ComponentModel.DataAnnotations;

namespace RegAPI.Models
{
    public class Credit
    {
        [Key]
        public int Id { get; set; }

        public string Username { get; set; }

        public int Amount { get; set; }
    }
}