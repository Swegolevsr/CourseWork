using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using View;

namespace Presenter
{
    public class ReservationPresenter
    {
        private IModel<Reservation> model;
        private IView view;
        /// <summary>
        /// Конструктор презентера
        /// </summary>
        /// <param name="view">Слой view</param>
        /// <param name="model">Слой model</param>
        public ReservationPresenter(IView view, IModel<Reservation> model)
        {
            this.model = model;
            this.view = view;

            model.DataChanged += OnModelDataChanged;
            view.AddDataEvent += OnAddData;
            view.DeleteDataEvent += model.Delete;
            model.InvokeDataChanged();
        }

        private void OnModelDataChanged(IEnumerable<Reservation> reservations)
        {
            List<ReservationEventArgs> args = new List<ReservationEventArgs>();
            foreach (Reservation rs in reservations)
            {
                args.Add(new ReservationEventArgs()
                {
                    Booker = rs.Booker,
                    Room = rs.Room,
                    Date = rs.Date
                });
            }
            view.RedrawForm(args);
        }

        private void OnAddData(EventArgs data)
        {
            ReservationEventArgs args = data as ReservationEventArgs;
            Reservation reservation = new Reservation();
            reservation.Booker = args.Booker;
            reservation.Date = args.Date;
            reservation.Room = args.Room;
            model.Add(reservation.Booker, reservation.Date, reservation.Room);
        }
    }
}
