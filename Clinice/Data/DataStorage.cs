namespace Clinice.Data
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Serialization;
    using Clinice.Model;

    public class DataStorage
    {
        public List<Patient> LoadPatients()
        {
            var patients = LoadFromFile<List<Patient>>(PatientsFilePath.Path, "Patients") ?? new List<Patient>();
            if (patients.Any())
            {
                Patient.SetLastId(patients.Max(p => p.Id));
            }
            return patients;
        }

        public List<Doctor> LoadDoctors()
        {
            return LoadFromFile<List<Doctor>>(DoctorsFilePath.Path, "Doctors") ?? new List<Doctor>();
        }

        public List<Appointment> LoadAppointments()
        {
            return LoadFromFile<List<Appointment>>(AppointmentsFilePath.Path, "Appointments") ?? new List<Appointment>();
        }

        public void SaveAllData(List<Patient> patients, List<Doctor> doctors, List<Appointment> appointments)
        {
            SaveToFile(patients, PatientsFilePath.Path, "Patients");
            SaveToFile(doctors, DoctorsFilePath.Path, "Doctors");
            SaveToFile(appointments, AppointmentsFilePath.Path, "Appointments");
        }

        private void SaveToFile<T>(T data, string filePath, string rootElementName)
        {
            var serializer = new XmlSerializer(typeof(T), new XmlRootAttribute(rootElementName));
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(string.Empty, string.Empty);
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, data, namespaces);
            }
        }

        private T LoadFromFile<T>(string filePath, string rootElementName)
        {
            if (!File.Exists(filePath))
                return default;

            var serializer = new XmlSerializer(typeof(T), new XmlRootAttribute(rootElementName));
            using (var reader = new StreamReader(filePath))
            {
                return (T)serializer.Deserialize(reader);
            }
        }
    }
}
