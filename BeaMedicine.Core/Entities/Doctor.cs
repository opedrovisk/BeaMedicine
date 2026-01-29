using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BeaMedicine.Core.Entities
{
    public class Doctor : User
    {
        public string Speciality { get; protected set; }

        protected Doctor() { }

        public Doctor(
            string name,
            string email,
            string phoneNumber,
            DateTime birthDate,
            string cep,
            string speciality)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            BirthDate = birthDate;
            CEP = cep;
            Speciality = speciality;
        }
    }
}
