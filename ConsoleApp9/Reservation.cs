using System;

namespace ConsoleApp9
{
    enum ReservationStatus { Pending, Confirmed, Cancelled, Completed }

    class Reservation
    {
        public int Id;
        public string CustomerName;
        public int TableNumber;
        public DateTime DateTime;

        private ReservationStatus _status;

        public ReservationStatus Status => _status;

        public Reservation(int id, string name, int table, DateTime dt)
        {
            Id = id;
            CustomerName = name;
            TableNumber = table;
            DateTime = dt;
            _status = ReservationStatus.Pending;
        }

        public void Confirm()
        {
            if (_status == ReservationStatus.Pending)
                _status = ReservationStatus.Confirmed;
        }

        public void Cancel()
        {
            if (_status != ReservationStatus.Completed)
                _status = ReservationStatus.Cancelled;
        }

        public void MarkAsCompleted()
        {
            if (_status == ReservationStatus.Confirmed)
                _status = ReservationStatus.Completed;
        }
    }

}
