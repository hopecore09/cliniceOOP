namespace Clinice.Model
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot("Appointment")]
    public class Appointment
    {
        private int _patientId;
        private int _doctorId;
        private DateTime _appointmentDateTime;

        [XmlElement("PatientId")]
        public int PatientId
        {
            get { return _patientId; }
            set { _patientId = value; }
        }

        [XmlElement("DoctorId")]
        public int DoctorId
        {
            get { return _doctorId; }
            set { _doctorId = value; }
        }

        [XmlElement("AppointmentDateTime")]
        public DateTime AppointmentDateTime
        {
            get { return _appointmentDateTime; }
            set { _appointmentDateTime = value; }
        }
    }
}
