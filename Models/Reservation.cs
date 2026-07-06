using System;

namespace SPMS.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int UserId { get; set; }
        public int SlotId { get; set; }
        public DateTime CreatedAt { get; set; }

        public Reservation(int reservationId, int userId, int slotId, DateTime createdAt)
        {
            ReservationId = reservationId;
            UserId = userId;
            SlotId = slotId;
            CreatedAt = createdAt;
        }
    }
}
