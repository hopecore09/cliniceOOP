namespace Clinice
{
    public class ClinicSystem
    {
        private DataStorage _dataStorage = new DataStorage();
        private List<Appointment> _appointments = new List<Appointment>();
        private List<Patient> _patients; private List<Doctor> _doctors;

        public ClinicSystem()
        {
            _appointments = _dataStorage.LoadAppointments();
            _patients = _dataStorage.LoadPatients(); 
            _doctors = _dataStorage.LoadDoctors(); 
        }

        public void AddPatient(Patient patient)
        {
            _dataStorage.SavePatient(patient);
            _patients.Add(patient);
        }

        public List<Patient> SearchPatients(string query)
        {
            return _patients
                .Where(p => p.FirstName.Contains(query) || p.LastName.Contains(query) || p.Address.Contains(query))
                .ToList();
        }

        public List<Patient> GetAllPatients()
        {
            return _patients;
        }

        public List<Appointment> GetPatientHistory(Patient patient)
        {
            return _appointments
                .Where(a => a.Patient.LastName == patient.LastName)
                .ToList();
        }

        public List<Appointment> GetFutureAppointments(Patient patient)
        {
            return _appointments
                .Where(a => a.Patient.LastName == patient.LastName && a.AppointmentDateTime > DateTime.Now)
                .ToList();
        }

        public List<Appointment> GetPatientAppointments(Patient patient)
        {
            return _appointments
                .Where(a => a.Patient.LastName == patient.LastName)
                .ToList();
        }

        public List<Doctor> GetDoctorsByType(DoctorType type)
        {
            return _doctors
                .Where(d => d.Type == type)
                .ToList();
        }

        public List<Doctor> GetAllDoctors()
        {
            return _doctors;
        }

        public bool IsTimeSlotOccupied(Doctor doctor, DateTime dateTime)
        {
            return _appointments
                .Any(a => a.Doctor.LastName == doctor.LastName && a.AppointmentDateTime == dateTime);
        }

        public void MakeAppointment(Patient patient, Doctor doctor, DateTime dateTime)
        {
            var appointment = new Appointment
            {
                Patient = patient,
                Doctor = doctor,
                AppointmentDateTime = dateTime
            };
            _appointments.Add(appointment);
            _dataStorage.SaveAppointment(appointment);
        }

        public void DeleteAppointment(Patient patient, Doctor doctor, DateTime appointmentTime)
        {
            var appointment = _appointments.FirstOrDefault(a => a.Patient.LastName == patient.LastName &&
                                                                a.Doctor.LastName == doctor.LastName &&
                                                                a.AppointmentDateTime == appointmentTime);
            if (appointment != null)
            {
                _appointments.Remove(appointment);
                _dataStorage.DeleteAppointment(appointment);
            }
        }
    }
}
