using System.Collections.Generic;
using SPMS.Models;

namespace SPMS.Repositories
{
    public interface IReservationRepository
    {
        void Add(Reservation reservation);
        Reservation GetById(int reservationId);
        List<Reservation> GetByUserId(int userId);
        List<Reservation> GetAll();
        void Delete(int reservationId);
    }
}
