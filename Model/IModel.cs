using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface IModel<T> where T : class
    {
        event Action<IEnumerable<T>> DataChanged;
        void Delete(int index);
        void Add(string booker, string date, int room);

        void InvokeDataChanged();
    }
}
