namespace Clinice
{
    using System;

    public class Patient
    {
        private string _firstName;
        private string _lastName;
        private DateTime _birthDate;
        private string _address;

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set { _birthDate = value; }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }
    }

}
