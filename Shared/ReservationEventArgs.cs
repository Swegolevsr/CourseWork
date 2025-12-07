using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Класс, который предоставляет данные, связанные с событием
    /// </summary>
    public class ReservationEventArgs : EventArgs
    {
        public string Booker { get; set; }
        public string Date { get; set; }
        public int Room { get; set; }
    }
}
