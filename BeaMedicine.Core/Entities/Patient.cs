using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Core.Entities
{
    public class Patient : User
    {
        protected Patient() { }

        public Patient (
            string name,
            string email,
            string phoneNumber,
            DateTime birthDate,
            string cep)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            BirthDate = birthDate;
            CEP = cep;
        }

    }
}
