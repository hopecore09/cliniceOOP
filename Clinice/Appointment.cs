namespace Clinice
{
    using System;

    public class Appointment
    {
        private Patient _patient;
        private Doctor _doctor;
        private DateTime _appointmentDateTime;

        public Patient Patient
        {
            get { return _patient; }
            set { _patient = value; }
        }

        public Doctor Doctor
        {
            get { return _doctor; }
            set { _doctor = value; }
        }

        public DateTime AppointmentDateTime
        {
            get { return _appointmentDateTime; }
            set { _appointmentDateTime = value; }
        }
    }

}
