using System.Collections.Generic;
using SPMS.Models;

namespace SPMS.Repositories
{
    public class InMemoryReservationRepository : IReservationRepository
    {
        private readonly List<Reservation> _reservations;
        private int _nextId = 1;

        public InMemoryReservationRepository()
        {
            _reservations = new List<Reservation>();
        }

        public void Add(Reservation reservation)
        {
            reservation.ReservationId = _nextId++;
            _reservations.Add(reservation);
        }

        public Reservation GetById(int reservationId)
        {
            foreach (Reservation r in _reservations)
            {
                if (r.ReservationId == reservationId) return r;
            }
            return null;
        }

        public List<Reservation> GetByUserId(int userId)
        {
            List<Reservation> result = new List<Reservation>();
            foreach (Reservation r in _reservations)
            {
                if (r.UserId == userId) result.Add(r);
            }
            return result;
        }

        public List<Reservation> GetAll() { return _reservations; }

        public void Delete(int reservationId)
        {
            for (int i = 0; i < _reservations.Count; i++)
            {
                if (_reservations[i].ReservationId == reservationId)
                {
                    _reservations.RemoveAt(i);
                    return;
                }
            }
        }
    }
}
