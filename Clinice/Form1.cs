namespace Clinice
{
    public partial class Form1 : Form
    {
        private ClinicSystem _clinicSystem = new ClinicSystem();
        private List<Patient> _patients;
        private List<Doctor> _doctors;
        private Patient _selectedPatient;

        public Form1()
        {
            InitializeComponent();
            this.Icon = new Icon("icon.ico");
            PopulateDoctorTypeComboBox();
        }


        private void PopulateDoctorTypeComboBox()
        {
            var doctorTypes = Enum.GetValues(typeof(DoctorType)).Cast<DoctorType>();
            doctorTypeComboBox.Items.AddRange(doctorTypes.Select(dt => dt.ToString()).ToArray());
        }

        private void ButtonPatients_Click(object sender, EventArgs e)
        {
            ShowPanel(mainMenuPanel, patientsPanel);
            LoadPatients();
        }

        private void ButtonAppointments_Click(object sender, EventArgs e)
        {
            ShowPanel(mainMenuPanel, makeAppointmentPanel);
        }

        private void ButtonRegisterPatient_Click(object sender, EventArgs e)
        {
            ShowPanel(mainMenuPanel, registerPatientPanel);
        }

        private void ButtonBackToMenuFromPatients_Click(object sender, EventArgs e)
        {
            ClearPanel(patientsPanel);
            ShowPanel(patientsPanel, mainMenuPanel);
        }

        private void ButtonBackToMenuFromAppointments_Click(object sender, EventArgs e)
        {
            ClearPanel(makeAppointmentPanel);
            ShowPanel(makeAppointmentPanel, mainMenuPanel);
        }

        private void ButtonBackToMenuFromRegister_Click(object sender, EventArgs e)
        {
            ClearPanel(registerPatientPanel);
            ShowPanel(registerPatientPanel, mainMenuPanel);
        }

        private void ButtonSubmitRegisterPatient_Click(object sender, EventArgs e)
        {
            if (ValidateRegisterPatientInputs())
            {
                var patient = new Patient
                {
                    FirstName = firstNameRegisterTextBox.Text,
                    LastName = lastNameRegisterTextBox.Text,
                    BirthDate = birthDateRegisterPicker.Value,
                    Address = addressRegisterTextBox.Text
                };
                _clinicSystem.AddPatient(patient);
                MessageBox.Show("Пациент успешно зарегистрирован!");
                ClearPanel(registerPatientPanel);
                ShowPanel(registerPatientPanel, mainMenuPanel);
            }
        }

        private bool ValidateRegisterPatientInputs()
        {
            if (string.IsNullOrWhiteSpace(firstNameRegisterTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameRegisterTextBox.Text) ||
                string.IsNullOrWhiteSpace(addressRegisterTextBox.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены.");
                return false;
            }

            if (birthDateRegisterPicker.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("Дата рождения не может быть в будущем.");
                return false;
            }

            return true;
        }

        private void ButtonViewHistory_Click(object sender, EventArgs e)
        {
            if (patientsGridView.CurrentRow != null)
            {
                var patient = (Patient)patientsGridView.CurrentRow.DataBoundItem;
                var history = _clinicSystem.GetPatientHistory(patient);
                MessageBox.Show($"История записей:\n{string.Join("\n", history.Select(h => $"{h.AppointmentDateTime}: {h.Doctor.LastName} {h.Doctor.Initials}, кабинет {h.Doctor.Office}, тип врача: {h.Doctor.Type}"))}");
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите пациента из списка.");
            }
        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            var query = searchTextBox.Text;
            _patients = _clinicSystem.SearchPatients(query) ?? new List<Patient>();
            patientsGridView.DataSource = _patients;
        }

        private void ButtonSearchPatient_Click(object sender, EventArgs e)
        {
            var query = searchPatientTextBox.Text;
            _patients = _clinicSystem.SearchPatients(query) ?? new List<Patient>();
            appointmentsGridView.DataSource = _patients;
        }

        private void ButtonSelectPatient_Click(object sender, EventArgs e)
        {
            if (appointmentsGridView.CurrentRow != null)
            {
                _selectedPatient = (Patient)appointmentsGridView.CurrentRow.DataBoundItem;
                MessageBox.Show($"Пациент {_selectedPatient.FirstName} {_selectedPatient.LastName} выбран.");

                doctorTypeComboBox.Visible = true;
                buttonSearchDoctor.Visible = true;
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите пациента из списка.");
            }
        }

        private void ButtonMakeAppointment_Click(object sender, EventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Сначала выберите пациента.");
                return;
            }

            if (doctorTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите тип врача.");
                return;
            }

            if (appointmentsGridView.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите врача и время.");
                return;
            }

            var appointment = appointmentsGridView.CurrentRow.DataBoundItem;
            if (appointment == null)
            {
                MessageBox.Show("Не удалось получить данные записи. Пожалуйста, попробуйте снова.");
                return;
            }

            var doctorName = appointment.GetType().GetProperty("DoctorName")?.GetValue(appointment)?.ToString();
            var doctorOffice = appointment.GetType().GetProperty("Office")?.GetValue(appointment)?.ToString();
            var appointmentTime = (DateTime)appointment.GetType().GetProperty("AppointmentTime")?.GetValue(appointment);

            if (doctorName == null || doctorOffice == null || appointmentTime == null)
            {
                MessageBox.Show("Не удалось получить данные о докторе или времени записи. Пожалуйста, попробуйте снова.");
                return;
            }

            var doctor = _doctors.FirstOrDefault(d => $"{d.LastName} {d.Initials}" == doctorName && d.Office == doctorOffice);

            _clinicSystem.MakeAppointment(_selectedPatient, doctor, appointmentTime);
            MessageBox.Show("Запись успешно создана!");

            ClearPanel(makeAppointmentPanel);
        }


        private void ButtonSearchDoctor_Click(object sender, EventArgs e)
        {

                if (_selectedPatient == null)
                {
                    MessageBox.Show("Пожалуйста, сначала выберите пациента.");
                    return;
                }

                if (doctorTypeComboBox.SelectedIndex == -1)
                {
                    MessageBox.Show("Пожалуйста, выберите тип врача.");
                    return;
                }

                var doctorType = (DoctorType)Enum.Parse(typeof(DoctorType), doctorTypeComboBox.SelectedItem.ToString());
                _doctors = _clinicSystem.GetDoctorsByType(doctorType);

                var startDate = DateTime.Now.Date;
                var endDate = startDate.AddDays(7);

                var doctorsWithAvailableSlots = new List<DoctorAvailability>();

                foreach (var doctor in _doctors)
                {
                    var hasAvailableSlot = false;
                    var availableAppointments = new List<DateTime>();
                    for (var date = startDate; date <= endDate; date = date.AddDays(1))
                    {
                        if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                        {
                            var dailyAppointments = doctor.AppointmentTimes.Select(time => date.Add(DateTime.Parse(time).TimeOfDay))
                                .Where(a => a > DateTime.Now &&
                                            !_clinicSystem.IsTimeSlotOccupied(doctor, a))
                                .ToList();

                            if (dailyAppointments.Any())
                            {
                                hasAvailableSlot = true;
                                availableAppointments.AddRange(dailyAppointments);
                            }
                        }
                    }
                    if (hasAvailableSlot)
                    {
                        doctorsWithAvailableSlots.Add(new DoctorAvailability
                        {
                            DoctorName = $"{doctor.LastName} {doctor.Initials}",
                            Office = doctor.Office,
                            AvailableAppointments = availableAppointments
                        });
                    }
                }

                var displayData = doctorsWithAvailableSlots.Select(d => new
                {
                    d.DoctorName,
                    d.Office,
                    AvailableAppointments = string.Join(", ", d.AvailableAppointments.Select(a => a.ToString("dd MMM yyyy HH:mm")))
                }).ToList();

                appointmentsGridView.DataSource = displayData;

                if (!doctorsWithAvailableSlots.Any())
                {
                    MessageBox.Show("Нет доступных врачей для выбранной недели. Попробуйте выбрать другой тип врача.");
                }
            

        }

        private void UpdateAvailableAppointmentTimes()
        {
            if (_selectedPatient == null || doctorTypeComboBox.SelectedIndex == -1)
            {
                return;
            }

            var doctorType = (DoctorType)Enum.Parse(typeof(DoctorType), doctorTypeComboBox.SelectedItem.ToString());
            _doctors = _clinicSystem.GetDoctorsByType(doctorType);

            var startDate = DateTime.Now.Date;
            var endDate = startDate.AddDays(7);

            var availableAppointments = new List<dynamic>();

            foreach (var doctor in _doctors)
            {
                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    {
                        availableAppointments.AddRange(
                            doctor.AppointmentTimes.Select(time => new
                            {
                                Doctor = doctor,
                                AppointmentTime = date.Add(DateTime.Parse(time).TimeOfDay),
                                Office = doctor.Office,
                                DoctorName = $"{doctor.LastName} {doctor.Initials}"
                            })
                            .Where(a => a.AppointmentTime > DateTime.Now &&
                                        !_clinicSystem.IsTimeSlotOccupied(doctor, a.AppointmentTime))
                        );
                    }
                }
            }

            appointmentsGridView.DataSource = availableAppointments;

            if (!availableAppointments.Any())
            {
                MessageBox.Show("Нет доступных временных слотов для выбранных дат. Попробуйте выбрать другой тип врача.");
            }
        }

        private void AppointmentsGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
                if (e.RowIndex >= 0)
                {
                    var selectedPatient = appointmentsGridView.Rows[e.RowIndex].DataBoundItem as Patient;
                    if (selectedPatient != null)
                    {
                        _selectedPatient = selectedPatient;
                        MessageBox.Show($"Пациент {_selectedPatient.FirstName} {_selectedPatient.LastName} выбран.");

                        doctorTypeComboBox.Visible = true;
                        buttonSearchDoctor.Visible = true;
                    }
                    else
                    {
                        var selectedDoctorName = appointmentsGridView.Rows[e.RowIndex].Cells["DoctorName"].Value.ToString();
                        var selectedDoctorOffice = appointmentsGridView.Rows[e.RowIndex].Cells["Office"].Value.ToString();
                        var doctor = _doctors.FirstOrDefault(d => $"{d.LastName} {d.Initials}" == selectedDoctorName && d.Office == selectedDoctorOffice);

                        if (doctor != null)
                        {
                            var startDate = DateTime.Now.Date;
                            var endDate = startDate.AddDays(7);

                            var availableAppointments = new List<dynamic>();

                            for (var date = startDate; date <= endDate; date = date.AddDays(1))
                            {
                                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                                {
                                    availableAppointments.AddRange(
                                        doctor.AppointmentTimes.Select(time => new
                                        {
                                            DoctorName = $"{doctor.LastName} {doctor.Initials}",
                                            AppointmentTime = date.Add(DateTime.Parse(time).TimeOfDay),
                                            Office = doctor.Office
                                        })
                                        .Where(a => a.AppointmentTime > DateTime.Now &&
                                                    !_clinicSystem.IsTimeSlotOccupied(doctor, a.AppointmentTime))
                                    );
                                }
                            }

                            appointmentsGridView.DataSource = availableAppointments;

                            var backButton = makeAppointmentPanel.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Назад");
                            backButton.Click -= new EventHandler(ButtonBackToMainMenu_Click);
       

                            if (!availableAppointments.Any())
                            {
                                MessageBox.Show("Нет доступных временных слотов для выбранной недели. Попробуйте выбрать другого врача.");
                            }
                        }
                    }
                }
        }

        private void ButtonBackToMainMenu_Click(object sender, EventArgs e)
        {
            ShowPanel(makeAppointmentPanel, mainMenuPanel);
        }

        private void ShowPanel(Panel hidePanel, Panel showPanel)
        {
            hidePanel.Visible = false;
            showPanel.Visible = true;
        }

        private void PatientsGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var selectedPatient = patientsGridView.Rows[e.RowIndex].DataBoundItem as Patient;
                    if (selectedPatient != null)
                    {
                        _selectedPatient = selectedPatient; 
                        Console.WriteLine($"Выбранный пациент: {_selectedPatient.FirstName} {_selectedPatient.LastName}");

                        var futureAppointments = _clinicSystem.GetFutureAppointments(selectedPatient);

                        if (!futureAppointments.Any())
                        {
                            MessageBox.Show("У данного пациента нет будущих записей.");
                            return;
                        }

                        patientsGridView.DataSource = futureAppointments.Select(a => new
                        {
                            DoctorLastName = a.Doctor.LastName,
                            DoctorInitials = a.Doctor.Initials,
                            DoctorOffice = a.Doctor.Office,
                            AppointmentDateTime = a.AppointmentDateTime,
                            DoctorType = a.Doctor.Type
                        }).ToList();

                        MessageBox.Show("Выбраны записи пациента.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при получении записей пациента: {ex.Message}");
            }
        }




        private void LoadUpcomingAppointments(Patient patient)
        {
            var upcomingAppointments = _clinicSystem.GetPatientAppointments(patient)
                .Where(a => a.AppointmentDateTime > DateTime.Now)
                .Select(a => new
                {
                    a.Doctor.LastName,
                    a.Doctor.Initials,
                    a.Doctor.Office,
                    AppointmentTime = a.AppointmentDateTime.ToString("dd MMM yyyy HH:mm"),
                    DoctorType = a.Doctor.Type
                })
                .ToList();

            appointmentsGridView.DataSource = upcomingAppointments;

            if (!upcomingAppointments.Any())
            {
                MessageBox.Show("Нет записей, которые можно отменить.");
            }
        }

        private void DeleteAppointmentButton_Click(object sender, EventArgs e)
        {
            if (patientsGridView.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.");
                return;
            }

            var appointment = patientsGridView.CurrentRow.DataBoundItem;
            if (appointment == null)
            {
                MessageBox.Show("Не удалось получить данные записи. Пожалуйста, попробуйте снова.");
                return;
            }

            var doctorName = appointment.GetType().GetProperty("DoctorLastName")?.GetValue(appointment)?.ToString();
            var doctorInitials = appointment.GetType().GetProperty("DoctorInitials")?.GetValue(appointment)?.ToString();
            var doctorOffice = appointment.GetType().GetProperty("DoctorOffice")?.GetValue(appointment)?.ToString();
            var appointmentTime = (DateTime)appointment.GetType().GetProperty("AppointmentDateTime")?.GetValue(appointment);

            if (doctorName == null || doctorInitials == null || doctorOffice == null || appointmentTime == null)
            {
                MessageBox.Show("Не удалось получить данные о докторе или времени записи. Пожалуйста, попробуйте снова.");
                return;
            }

            var doctor = _clinicSystem.GetAllDoctors().FirstOrDefault(d => d.LastName == doctorName 
            && d.Initials == doctorInitials 
            && d.Office == doctorOffice);

            var selectedPatient = _selectedPatient;
            if (selectedPatient == null)
            {
                MessageBox.Show("Не удалось найти выбранного пациента. Пожалуйста, попробуйте снова.");
                return;
            }
            else
            {
                Console.WriteLine($"Пациент для удаления: {selectedPatient.FirstName} {selectedPatient.LastName}");
                Console.WriteLine($"Данные для удаления: Доктор - {doctor.LastName}, Время - {appointmentTime}");
            }

            _clinicSystem.DeleteAppointment(selectedPatient, doctor, appointmentTime);
            MessageBox.Show("Запись успешно удалена!");

            var futureAppointments = _clinicSystem.GetFutureAppointments(selectedPatient);
            if (futureAppointments.Any())
            {
                patientsGridView.DataSource = futureAppointments.Select(a => new
                {
                    DoctorLastName = a.Doctor.LastName,
                    DoctorInitials = a.Doctor.Initials,
                    DoctorOffice = a.Doctor.Office,
                    AppointmentDateTime = a.AppointmentDateTime,
                    DoctorType = a.Doctor.Type
                }).ToList();
            }
            else
            {
                LoadPatients();
            }
        }




        private void ClearPanel(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Text = "";
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Now;
                }
                else if (control is DataGridView dataGridView)
                {
                    dataGridView.DataSource = null;
                }
            }
        }

        private void LoadPatients()
        {
            _patients = _clinicSystem.GetAllPatients();
            patientsGridView.DataSource = _patients;
        }

        public class DoctorAvailability
        {
            public string DoctorName { get; set; }
            public string Office { get; set; }
            public List<DateTime> AvailableAppointments { get; set; }
        }
    }
}