using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }

        // ID from CentralAuth service
        public Guid ExternalUserId { get; private set; }

        public string FullName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }

        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Guid? AssignedUserId { get; private set; }

        public void AssignTo(Guid userId) => AssignedUserId = userId;
        private User() { }

        public static User Create(
            Guid externalUserId,
            string fullName,
            string email)
        {
            if (externalUserId == Guid.Empty)
                throw new ArgumentException("External user ID is required.");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            return new User
            {
                Id = Guid.NewGuid(),
                ExternalUserId = externalUserId,
                FullName = fullName,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
