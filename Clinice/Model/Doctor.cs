namespace Clinice.Model
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot("Doctor")]
    public class Doctor
    {
        private int _id;
        private string _lastName_initials;
        private string _office;
        private List<string> _appointmentTimes;
        private DoctorType _type;

        [XmlElement("Id")]
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        [XmlElement("LastName")]
        public string LastName
        {
            get { return _lastName_initials; }
            set { _lastName_initials = value; }
        }

        [XmlElement("Office")]
        public string Office
        {
            get { return _office; }
            set { _office = value; }
        }

        [XmlArray("AppointmentTimes")]
        [XmlArrayItem("Time")]
        public List<string> AppointmentTimes
        {
            get { return _appointmentTimes; }
            set { _appointmentTimes = value; }
        }

        [XmlElement("Type")]
        public DoctorType Type
        {
            get { return _type; }
            set { _type = value; }
        }
    }
}
