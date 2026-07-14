using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Domain.Entities
{
    public abstract class User
    {
        public Guid Id { get; protected set; }

        public string Name { get; protected set; }

        public string Email { get; protected set; }

        public string PhoneNumber { get; protected set; }

        public DateTime BirthDate { get; protected set; }

        public string CEP { get; protected set; }

        public string? ProfilePictureUrl { get; protected set; }

        protected User() { }

        public string IdentityUserId { get; protected set; }

        public void UpdateProfile(string name, string phoneNumber, string cep, DateTime birthDate)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            CEP = cep;
            BirthDate = birthDate;
        }

        public void SetProfilePicture(string? profilePictureUrl)
        {
            ProfilePictureUrl = profilePictureUrl;
        }

    }
}