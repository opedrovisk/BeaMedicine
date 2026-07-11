using BeaMedicine.Domain.Enums;
﻿using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BeaMedicine.Domain.Entities
{
    public class Doctor : User
    {
        public FemaleSpeciality Speciality { get; protected set; }

        protected Doctor() { }

        public Doctor(
            string name,
            string email,
            string phoneNumber,
            DateTime birthDate,
            string cep,
            FemaleSpeciality speciality,
            string identityUserId)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            BirthDate = birthDate;
            CEP = cep;
            Speciality = speciality;
            IdentityUserId = identityUserId;
        }
    }
}
