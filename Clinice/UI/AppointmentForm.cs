using Clinice.Model;
using Clinice.Service;

namespace Clinice
{
    public partial class AppointmentForm : Form
    {
        private ClinicSystem _clinicSystem;
        private List<Doctor> _doctors;
        private Patient _selectedPatient;
        private int _sortColumn = -1;
        private bool _sortAscending = true;

        public AppointmentForm(ClinicSystem clinicSystem, Patient patient)
        {
            InitializeComponent();
            _clinicSystem = clinicSystem;
            _selectedPatient = patient;
            PopulateDoctorTypeComboBox();
            InitializeListViewAppointments();
            ShowIcon = false;
        }

        private void InitializeListViewAppointments()
        {
            listViewAppointments.ColumnClick += new ColumnClickEventHandler(ListViewAppointments_ColumnClick);
        }

        private void ListViewAppointments_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column != _sortColumn)
            {
                _sortColumn = e.Column;
                _sortAscending = true;
            }
            else
            {
                _sortAscending = !_sortAscending;
            }

            listViewAppointments.ListViewItemSorter = new ListViewItemComparer(e.Column, _sortAscending);
        }

        private void PopulateDoctorTypeComboBox()
        {
            var doctorTypes = Enum.GetValues(typeof(DoctorType)).Cast<DoctorType>();
            doctorTypeComboBox.Items.AddRange(doctorTypes.Select(dt => dt.ToString()).ToArray());
        }

        private void ButtonSearchDoctor_Click(object sender, EventArgs e)
        {
            if (doctorTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите специализацию врача.");
                return;
            }

            var doctorType = (DoctorType)Enum.Parse(typeof(DoctorType), doctorTypeComboBox.SelectedItem.ToString());
            _doctors = _clinicSystem.GetDoctorsByType(doctorType);
            UpdateAvailableAppointmentTimes();
        }

        private void UpdateAvailableAppointmentTimes()
        {
            var startDate = DateTime.Now.Date;
            var endDate = startDate.AddDays(7);

            var availableAppointments = new List<dynamic>();

            foreach (var doctor in _doctors)
            {
                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    {
                        availableAppointments.AddRange(
                            doctor.AppointmentTimes.Select(time => new
                            {
                                DoctorId = doctor.Id,
                                AppointmentTime = date.Add(DateTime.Parse(time).TimeOfDay),
                                Office = doctor.Office,
                                DoctorName = doctor.LastName
                            })
                            .Where(a => a.AppointmentTime > DateTime.Now &&
                                        !_clinicSystem.IsTimeSlotOccupied(doctor.Id, a.AppointmentTime))
                        );
                    }
                }
            }

            listViewAppointments.Items.Clear();
            foreach (var appointment in availableAppointments)
            {
                var item = new ListViewItem(appointment.DoctorName);
                item.SubItems.Add(appointment.Office);
                item.SubItems.Add(appointment.AppointmentTime.ToString("dd MMM yyyy HH:mm"));
                item.Tag = appointment;
                listViewAppointments.Items.Add(item);
            }

            if (!availableAppointments.Any())
            {
                MessageBox.Show("Нет доступных врачей по данной специализации.");
            }
        }

        private void ButtonMakeAppointment_Click(object sender, EventArgs e)
        {
            if (listViewAppointments.SelectedItems.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите врача и время.");
                return;
            }

            var appointment = listViewAppointments.SelectedItems[0].Tag as dynamic;
            if (appointment == null)
            {
                MessageBox.Show("Не удалось получить данные записи. Пожалуйста, попробуйте снова.");
                return;
            }

            var doctorId = appointment.DoctorId;
            var appointmentTime = appointment.AppointmentTime;

            if (doctorId == null || appointmentTime == null)
            {
                MessageBox.Show("Не удалось получить данные о докторе или времени записи. Пожалуйста, попробуйте снова.");
                return;
            }

            if (_clinicSystem.IsPatientTimeSlotOccupied(_selectedPatient.Id, appointmentTime))
            {
                MessageBox.Show("Пациент уже записан на это время.");
                return;
            }

            _clinicSystem.MakeAppointment(_selectedPatient.Id, doctorId, appointmentTime);
            MessageBox.Show("Запись успешно создана!");
            this.Close();
        }

    }
}
