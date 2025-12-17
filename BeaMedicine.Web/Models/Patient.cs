

using System.ComponentModel.DataAnnotations;

namespace BeaMedicine.Domain.Models
{
    public class Patient
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public int PhoneNumber { get; set; }

        public DateTime DateOfBirth { get; set; }

        public int CEP { get; set; }


    }
}
