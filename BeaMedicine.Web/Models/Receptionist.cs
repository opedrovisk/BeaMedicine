using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Domain.Models
{
    public class Receptionist
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CEP { get; set; }

    }
}
