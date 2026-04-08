using Clinice.Model;
using Clinice.Service;

namespace Clinice
{
    public partial class RegistrationForm : Form
    {
        private ClinicSystem _clinicSystem;

        public RegistrationForm(ClinicSystem clinicSystem)
        {
            InitializeComponent();
            _clinicSystem = clinicSystem;
            ShowIcon = false;
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                var patient = new Patient
                {
                    FullName = fullNameTextBox.Text,
                    BirthDate = birthDatePicker.Value,
                    Gender = genderComboBox.SelectedItem.ToString(),
                    Address = addressTextBox.Text,
                    PhoneNumber = phoneNumberTextBox.Text
                };

                if (IsPatientAlreadyRegistered(patient))
                {
                    MessageBox.Show("Пациент с таким именем и датой рождения уже зарегистрирован.");
                }
                else
                {
                    _clinicSystem.AddPatient(patient);
                    MessageBox.Show("Пациент успешно зарегистрирован!");
                    this.Close();
                }
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(fullNameTextBox.Text) ||
                genderComboBox.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(addressTextBox.Text) ||
                string.IsNullOrWhiteSpace(phoneNumberTextBox.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены.");
                return false;
            }

            var fullNameParts = fullNameTextBox.Text.Trim().Split(' ');
            if (fullNameParts.Length != 3)
            {
                MessageBox.Show("Полное имя должно состоять из трех слов (например, 'Иван Иванов Иванович').");
                return false;
            }

            if (birthDatePicker.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("Дата рождения не может быть в будущем.");
                return false;
            }

            return true;
        }

        private bool IsPatientAlreadyRegistered(Patient patient)
        {
            var allPatients = _clinicSystem.GetAllPatients();
            return allPatients.Any(p => p.FullName == patient.FullName && p.BirthDate.Date == patient.BirthDate.Date);
        }
    }
}
