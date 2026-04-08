using Clinice.Model;
using Clinice.Service;

namespace Clinice
{
    public partial class AppointmentListForm : Form
    {
        private ClinicSystem _clinicSystem;
        private Patient _patient;
        private bool _isHistory;

        public AppointmentListForm(ClinicSystem clinicSystem, Patient patient, bool isHistory)
        {
            InitializeComponent();
            _clinicSystem = clinicSystem;
            _patient = patient;
            _isHistory = isHistory;
            ShowIcon = false;

            buttonCancelAppointment.Visible = !_isHistory;

            this.Text = _isHistory ? "История посещений" : "Записи пациента";

            LoadAppointments();
        }

        private void LoadAppointments()
        {
            List<Appointment> appointments;

            if (_isHistory)
            {
                appointments = _clinicSystem.GetPatientAppointments(_patient.Id)
                    .Where(a => a.AppointmentDateTime < DateTime.Now).ToList();
            }
            else
            {
                appointments = _clinicSystem.GetPatientAppointments(_patient.Id)
                    .Where(a => a.AppointmentDateTime >= DateTime.Now).ToList();
            }

            listViewAppointments.Items.Clear();
            foreach (var appointment in appointments)
            {
                var doctor = _clinicSystem.GetAllDoctors().FirstOrDefault(d => d.Id == appointment.DoctorId);
                if (doctor != null)
                {
                    var item = new ListViewItem(doctor.LastName);
                    item.SubItems.Add(doctor.Office);
                    item.SubItems.Add($"{appointment.AppointmentDateTime.ToShortDateString()} {appointment.AppointmentDateTime.ToShortTimeString()}");
                    item.SubItems.Add(doctor.Type.ToString());
                    item.Tag = appointment;
                    listViewAppointments.Items.Add(item);
                }
            }
        }

        private void buttonCancelAppointment_Click(object sender, EventArgs e)
        {
            if (listViewAppointments.SelectedItems.Count > 0)
            {
                var selectedAppointment = listViewAppointments.SelectedItems[0].Tag as Appointment;
                if (selectedAppointment != null)
                {
                    _clinicSystem.DeleteAppointment(selectedAppointment.PatientId, selectedAppointment.DoctorId, selectedAppointment.AppointmentDateTime);
                    listViewAppointments.Items.Remove(listViewAppointments.SelectedItems[0]);
                    MessageBox.Show("Запись успешно отменена.");
                }
            }
        }
    }
}
