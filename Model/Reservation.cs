using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Reservation
    {
        /// <summary>
        /// Номер комнаты
        /// </summary>
        public int Room { get; set; }
        /// <summary>
        /// Фамилия имя гостя
        /// </summary>
        public string Booker { get; set; }
        /// <summary>
        /// Дата бронирования
        /// </summary>
        public string Date { get; set; }
        
    }
}
