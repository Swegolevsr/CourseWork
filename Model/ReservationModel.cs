using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ReservationModel : IModel<Reservation>
    {
        private List<Reservation> reservations = new List<Reservation>
         {
            new Reservation { Booker = "Иванов Иван",      Room = 1, Date = "25.12.2025" },
            new Reservation { Booker = "Петров Пётр",      Room = 2, Date = "25.12.2025" },
            new Reservation { Booker = "Сидоров Сергей",   Room = 3, Date = "25.12.2025" },
            new Reservation { Booker = "Кузнецов Кирилл",  Room = 4,  Date = "25.12.2025" },
            new Reservation { Booker = "Смирнова Анна",    Room = 5,  Date = "25.12.2025" },
            new Reservation { Booker = "Васильева Мария",  Room = 6,  Date = "25.12.2025" },

            new Reservation { Booker = "Алексеева Дарья",  Room = 1,  Date = "26.12.2025" },
            new Reservation { Booker = "Григорьев Максим", Room = 2,  Date = "27.12.2025" },
            new Reservation { Booker = "Орлова Ксения",    Room = 3,  Date = "25.12.2025" },
            new Reservation { Booker = "Николаев Дмитрий", Room = 5,  Date = "24.12.2025" },
            new Reservation { Booker = "Федоров Артём",    Room = 7,  Date = "23.12.2025" }
        };
        public event Action<IEnumerable<Reservation>> DataChanged;
        /// <summary>
        /// Метод для удаления брони
        /// </summary>
        /// <param name="index">индекс брони на удаление</param>
        public void Delete(int index)
        {
            reservations.RemoveAt((index));
            InvokeDataChanged();
        }
        /// <summary>
        /// Метод для добавления брони
        /// </summary>
        /// <param name="booker">Фамилия Имя гостя</param>
        /// <param name="date">Дата бронирования</param>
        /// <param name="room">Комната отеля</param>
        public void Add(string booker, string date, int room)
        {
            if (string.IsNullOrWhiteSpace(booker) ||
                string.IsNullOrWhiteSpace(date) ||
                !isRoomAvailable(room, date) ||
                room <= 0)
                throw new ArgumentException("Все поля студента должны быть заполнены."); // бизнес-правило

            reservations.Add(new Reservation { Booker = booker, Date = date, Room = room });
            InvokeDataChanged();
        }
        /// <summary>
        /// Метод для уведомления об изменении списка бронирования
        /// </summary>
        public void InvokeDataChanged()
        {
            DataChanged?.Invoke(new List<Reservation>(reservations));
        }

        /// <summary>
        /// Приватный метод для проверки свободна ли комната в заданный день
        /// </summary>
        /// <param name="room">Номер комнаты</param>
        /// <param name="date">Дата бронирования</param>
        /// <returns></returns>
        private bool isRoomAvailable(int room, string date)
        {
            return !reservations.Exists(reservation =>
            reservation.Room == room &&
            reservation.Date == date);
        }

    }
}
