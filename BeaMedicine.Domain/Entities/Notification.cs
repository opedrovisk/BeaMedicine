using System;

namespace BeaMedicine.Domain.Entities
{
    /// <summary>Notificação exibida dentro do sistema. <see cref="UserId"/> é o Id de Patient, Doctor ou Recepcionist.</summary>
    public class Notification
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        public string Title { get; private set; }

        public string Message { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public bool IsRead { get; private set; }

        protected Notification() { }

        public Notification(Guid userId, string title, string message)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Title = title;
            Message = message;
            CreatedAtUtc = DateTime.UtcNow;
            IsRead = false;
        }
    }
}
