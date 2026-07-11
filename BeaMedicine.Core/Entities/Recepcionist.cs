using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Core.Entities
{
    public class Recepcionist : User
    {
        protected Recepcionist() { }

        public Recepcionist (
            string name,
            string email,
            string phoneNumber,
            DateTime birthDate,
            string cep,
            string identityUserId)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            BirthDate = birthDate;
            CEP = cep;
            IdentityUserId = identityUserId;
        }
    }
}
