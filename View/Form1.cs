using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    /// <summary>
    /// Класс для отображения данных о бронированиях
    /// </summary>
    public partial class ReservationView : Form, IView
    {
        public ReservationView()
        {
            InitializeComponent();

            listReservation.Columns.Clear();
            listReservation.Columns.Add("Номер комнаты", 140);
            listReservation.Columns.Add("Гость", 120);
            listReservation.Columns.Add("дата", 70);
        }
        /// <summary>
        /// Событие добавления события
        /// </summary>
        public event Action<EventArgs> AddDataEvent;
        /// <summary>
        /// Событие удаления события
        /// </summary>
        public event Action<int> DeleteDataEvent;

        /// <summary>
        /// Метод для перерисовки формы
        /// </summary>
        /// <param name="data">Данные о бронированиях</param>
        public void RedrawForm(IEnumerable<EventArgs> data)
        {
            listReservation.Items.Clear();
            foreach (ReservationEventArgs rs in data)
            {
                ListViewItem listViewItem = new ListViewItem(rs.Room.ToString());
                listViewItem.SubItems.Add(rs.Booker);
                listViewItem.SubItems.Add(rs.Date);

                listReservation.Items.Add(listViewItem);
            }
        }
 
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            int room = 0;
            if (string.IsNullOrWhiteSpace(tbBooker.Text) ||
                string.IsNullOrWhiteSpace(dateTimePicker.Value.ToShortDateString())
                )
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (!int.TryParse(tbRoom.Text, out room) ||
                room <= 0
                )
            {
                MessageBox.Show("Введите корректный номер комнаты.");
                return;
            }
            try
            {
                AddDataEvent?.Invoke(new ReservationEventArgs()
                {
                    Booker = tbBooker.Text,
                    Date = dateTimePicker.Value.ToShortDateString(),
                    Room = room
                });
            }
            catch
            {
                MessageBox.Show("Комната не свободна");
                return;
            }
            
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listReservation.SelectedItems.Count != 0)
            {
                DeleteDataEvent?.Invoke(listReservation.SelectedIndices[0]);
            }

            else
                MessageBox.Show("Номер вне диапазона.");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ReservationView_Load(object sender, EventArgs e)
        {

        }
    }
}
