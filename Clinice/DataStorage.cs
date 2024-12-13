namespace Clinice
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    public class DataStorage
    {
        public string PatientsFilePath { get; private set; } = "patients.xml";
        public string DoctorsFilePath { get; private set; } = "doctors.xml";
        public string AppointmentsFilePath { get; private set; } = "appointments.xml";

        public DataStorage()
        {
            InitializeXmlFile(PatientsFilePath, "Patients");
            InitializeXmlFile(DoctorsFilePath, "Doctors");
            InitializeXmlFile(AppointmentsFilePath, "Appointments");
        }

        private void InitializeXmlFile(string filePath, string rootElementName)
        {
            if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
            {
                var doc = new XDocument(new XElement(rootElementName));
                doc.Save(filePath);
            }
        }

        public void SavePatient(Patient patient)
        {
            var doc = XDocument.Load(PatientsFilePath);
            var existingPatient = doc.Descendants("Patient")
                .FirstOrDefault(p => p.Element("LastName").Value == patient.LastName);

            if (existingPatient != null)
            {
                existingPatient.SetElementValue("FirstName", patient.FirstName);
                existingPatient.SetElementValue("BirthDate", patient.BirthDate.ToString("o"));
                existingPatient.SetElementValue("Address", patient.Address);
            }
            else
            {
                doc.Root.Add(new XElement("Patient",
                    new XElement("FirstName", patient.FirstName),
                    new XElement("LastName", patient.LastName),
                    new XElement("BirthDate", patient.BirthDate.ToString("o")),
                    new XElement("Address", patient.Address)));
            }
            doc.Save(PatientsFilePath);
        }

        public void DeletePatient(string lastName)
        {
            var doc = XDocument.Load(PatientsFilePath);
            var patient = doc.Descendants("Patient")
                .FirstOrDefault(p => p.Element("LastName").Value == lastName);

            if (patient != null)
            {
                patient.Remove();
                doc.Save(PatientsFilePath);
            }
        }

        public void SaveAppointment(Appointment appointment)
        {
            var doc = XDocument.Load(AppointmentsFilePath);
            doc.Root.Add(new XElement("Appointment",
                new XElement("DoctorLastName", appointment.Doctor.LastName),
                new XElement("PatientLastName", appointment.Patient.LastName),
                new XElement("AppointmentDateTime", appointment.AppointmentDateTime.ToString("o"))));
            doc.Save(AppointmentsFilePath);
        }

        public void DeleteAppointment(Appointment appointment)
        {
            var doc = XDocument.Load(AppointmentsFilePath);
            var appointmentToDelete = doc.Descendants("Appointment")
                .FirstOrDefault(a => a.Element("DoctorLastName").Value == appointment.Doctor.LastName &&
                                     a.Element("PatientLastName").Value == appointment.Patient.LastName &&
                                     DateTime.Parse(a.Element("AppointmentDateTime").Value) == appointment.AppointmentDateTime);

            if (appointmentToDelete != null)
            {
                appointmentToDelete.Remove();
                doc.Save(AppointmentsFilePath);
                Console.WriteLine("Запись удалена из файла.");
            }
            else
            {
                Console.WriteLine("Запись не найдена для удаления.");
                Console.WriteLine($"Ищем доктора: {appointment.Doctor.LastName}, пациента: {appointment.Patient.LastName}, время: {appointment.AppointmentDateTime}");
            }
        }

        public List<Patient> LoadPatients()
        {
            var doc = XDocument.Load(PatientsFilePath);
            return doc.Descendants("Patient")
                .Select(p => new Patient
                {
                    FirstName = p.Element("FirstName").Value,
                    LastName = p.Element("LastName").Value,
                    BirthDate = DateTime.Parse(p.Element("BirthDate").Value),
                    Address = p.Element("Address").Value
                }).ToList();
        }

        public List<Doctor> LoadDoctors()
        {
            var doc = XDocument.Load(DoctorsFilePath);
            return doc.Descendants("Doctor")
                .Select(d => new Doctor
                {
                    LastName = d.Element("LastName").Value,
                    Initials = d.Element("Initials").Value,
                    Office = d.Element("Office").Value,
                    AppointmentTimes = d.Element("AppointmentTimes").Value.Split(',').ToList(),
                    Type = (DoctorType)Enum.Parse(typeof(DoctorType), d.Element("Type").Value)
                }).ToList();
        }

        public List<Appointment> LoadAppointments()
        {
            var doc = XDocument.Load(AppointmentsFilePath);
            var doctors = LoadDoctors();
            var patients = LoadPatients();

            return doc.Descendants("Appointment")
                .Select(a => new Appointment
                {
                    Doctor = doctors.FirstOrDefault(d => d.LastName == a.Element("DoctorLastName")?.Value),
                    Patient = patients.FirstOrDefault(p => p.LastName == a.Element("PatientLastName")?.Value),
                    AppointmentDateTime = DateTime.Parse(a.Element("AppointmentDateTime")?.Value)
                })
                .Where(a => a.Doctor != null && a.Patient != null)
                .ToList();
        }
    }
}
