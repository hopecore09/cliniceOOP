namespace Clinice.Model
{
    using System;
    using System.Xml.Serialization;

    [XmlRoot("Patient")]
    public class Patient
    {
        private static int _lastId = 0; 
        private int _id;
        private string _fullName;
        private DateTime _birthDate;
        private string _gender;
        private string _address;
        private string _phoneNumber;

        public Patient()
        {
            _id = ++_lastId; 
        }

        public static void SetLastId(int lastId)
        {
            _lastId = lastId;
        }

        [XmlElement("Id")]
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        [XmlElement("FullName")]
        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        [XmlElement("BirthDate")]
        public DateTime BirthDate
        {
            get { return _birthDate; }
            set { _birthDate = value; }
        }

        [XmlElement("Gender")]
        public string Gender
        {
            get { return _gender; }
            set { _gender = value; }
        }

        [XmlElement("Address")]
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        [XmlElement("PhoneNumber")]
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }
    }
}
