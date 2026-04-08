namespace Clinice.Service
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Clinice.Data;
    using Clinice.Model;

    public class ClinicSystem
    {
        private DataStorage _dataStorage = new DataStorage();
        private List<Appointment> _appointments;
        private List<Patient> _patients;
        private List<Doctor> _doctors;

        public ClinicSystem()
        {
            _patients = _dataStorage.LoadPatients();
            _doctors = _dataStorage.LoadDoctors();
            _appointments = _dataStorage.LoadAppointments();
        }

        public void AddPatient(Patient patient)
        {
            _patients.Add(patient);
        }

        public List<Patient> SearchPatients(string query)
        {
            return _patients
                .Where(p => p.FullName.Contains(query) || p.Address.Contains(query) || p.PhoneNumber.Contains(query))
                .ToList();
        }

        public List<Patient> GetAllPatients()
        {
            return _patients;
        }

        public List<Appointment> GetPatientHistory(int patientId)
        {
            return _appointments
                .Where(a => a.PatientId == patientId && a.AppointmentDateTime < DateTime.Now)
                .ToList();
        }

        public List<Appointment> GetFutureAppointments(int patientId)
        {
            return _appointments
                .Where(a => a.PatientId == patientId && a.AppointmentDateTime > DateTime.Now)
                .ToList();
        }

        public List<Appointment> GetPatientAppointments(int patientId)
        {
            return _appointments
                .Where(a => a.PatientId == patientId)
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

        public bool IsTimeSlotOccupied(int doctorId, DateTime dateTime)
        {
            return _appointments
                .Any(a => a.DoctorId == doctorId && a.AppointmentDateTime == dateTime);
        }

        public bool IsPatientTimeSlotOccupied(int patientId, DateTime dateTime)
        {
            return _appointments.Any(a => a.PatientId == patientId && a.AppointmentDateTime == dateTime);
        }


        public void MakeAppointment(int patientId, int doctorId, DateTime dateTime)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == patientId);
            var doctor = _doctors.FirstOrDefault(d => d.Id == doctorId);

            if (patient == null || doctor == null)
            {
                throw new ArgumentException("Invalid patient or doctor ID");
            }

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                AppointmentDateTime = dateTime
            };
            _appointments.Add(appointment);
        }


        public void DeleteAppointment(int patientId, int doctorId, DateTime appointmentTime)
        {
            var appointment = _appointments.FirstOrDefault(a => a.PatientId == patientId &&
                                                                a.DoctorId == doctorId &&
                                                                a.AppointmentDateTime == appointmentTime);
            if (appointment != null)
            {
                _appointments.Remove(appointment);
            }
        }

        public void DeletePatient(int patientId)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == patientId);
            if (patient != null)
            {
                _appointments.RemoveAll(a => a.PatientId == patientId);
                _patients.Remove(patient);
            }
        }


        public void SaveAllData()
        {
            _dataStorage.SaveAllData(_patients, _doctors, _appointments);
        }
    }
}
