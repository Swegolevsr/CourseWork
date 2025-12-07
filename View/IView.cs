using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View
{
    /// <summary>
    /// Интерфейс для отображения данных
    /// </summary>
    public interface IView
    {
        event Action<EventArgs> AddDataEvent;
        event Action<int> DeleteDataEvent;

        void RedrawForm(IEnumerable<EventArgs> data);
    }
}
