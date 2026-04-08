namespace Clinice
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Windows.Forms;
    using Clinice.Model;
    using Clinice.Service;

    public partial class MainForm : Form
    {
        private ClinicSystem _clinicSystem = new ClinicSystem();
        private List<Patient> _patients;
        private Patient _selectedPatient;
        private int _sortColumn = -1;
        private bool _sortAscending = true;

        public MainForm()
        {
            InitializeComponent();
            this.Icon = new Icon("icon.ico");
            LoadPatients();
        }

        private void ListViewPatients_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column != _sortColumn)
            {
                _sortColumn = e.Column;
                _sortAscending = true;
            }
            else
            {
                _sortAscending = !_sortAscending;
            }

            listViewPatients.ListViewItemSorter = new ListViewItemComparer(e.Column, _sortAscending);
        }

        private void ListViewPatients_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var focusedItem = listViewPatients.FocusedItem;
                if (focusedItem != null && focusedItem.Bounds.Contains(e.Location))
                {
                    contextMenuStripPatients.Show(Cursor.Position);
                }
            }
        }

        private void LoadPatients()
        {
            _patients = _clinicSystem.GetAllPatients();
            UpdateListViewPatients();
        }

        private void UpdateListViewPatients()
        {
            listViewPatients.Items.Clear();
            foreach (var patient in _patients)
            {
                var item = new ListViewItem(patient.FullName);
                item.SubItems.Add(patient.BirthDate.ToShortDateString());
                item.SubItems.Add(patient.Gender);
                item.SubItems.Add(patient.Address);
                item.SubItems.Add(patient.PhoneNumber);
                item.Tag = patient;
                listViewPatients.Items.Add(item);
            }
        }

        private void ClearPanel(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Now;
                }
                else if (control is ListView listView)
                {
                    listView.Items.Clear();
                }
            }
        }

        private void ShowPanel(Panel hidePanel, Panel showPanel)
        {
            hidePanel.Visible = false;
            showPanel.Visible = true;
        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            var query = searchTextBox.Text;
            _patients = _clinicSystem.SearchPatients(query) ?? new List<Patient>();
            UpdateListViewPatients();
        }

        private void ButtonSearchPatient_Click(object sender, EventArgs e)
        {
            var query = searchPatientTextBox.Text;
            _patients = _clinicSystem.SearchPatients(query) ?? new List<Patient>();
            UpdateListViewPatients();
        }

        private void contextMenuStripPatients_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            _selectedPatient = (Patient)listViewPatients.FocusedItem.Tag;

            switch (e.ClickedItem.Name)
            {
                case "viewHistoryToolStripMenuItem":
                    var historyForm = new AppointmentListForm(_clinicSystem, _selectedPatient, true);
                    historyForm.ShowDialog();
                    break;

                case "makeAppointmentToolStripMenuItem":
                    var appointmentForm = new AppointmentForm(_clinicSystem, _selectedPatient);
                    appointmentForm.ShowDialog();
                    break;

                case "viewAppointmentsToolStripMenuItem":
                    var appointmentListForm = new AppointmentListForm(_clinicSystem, _selectedPatient, false);
                    appointmentListForm.ShowDialog();
                    break;

                case "deletePatientToolStripMenuItem":
                    DeleteSelectedPatient();
                    break;

                default:
                    break;
            }
        }

        private void DeleteSelectedPatient()
        {
            if (listViewPatients.SelectedItems.Count > 0)
            {
                var selectedPatient = listViewPatients.SelectedItems[0].Tag as Patient;
                if (selectedPatient != null)
                {
                    var result = MessageBox.Show($"Вы уверены, что хотите удалить пациента {selectedPatient.FullName}?",
                                                 "Подтверждение удаления",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        _clinicSystem.DeletePatient(selectedPatient.Id);  // Используем PatientId
                        listViewPatients.Items.Remove(listViewPatients.SelectedItems[0]);
                        MessageBox.Show("Пациент успешно удален.");
                    }
                }
            }
        }


        private void searchTextBox_Enter(object sender, EventArgs e)
        {
            if (searchTextBox.Text == "Поиск...")
            {
                searchTextBox.Text = "";
                searchTextBox.ForeColor = Color.Black;
            }
        }

        private void searchTextBox_Leave(object sender, EventArgs e)
        {
            if (searchTextBox.Text == "")
            {
                searchTextBox.Text = "Поиск...";
                searchTextBox.ForeColor = Color.Gray;
            }
        }

        private void searchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ButtonSearch_Click(this, new EventArgs());
                e.SuppressKeyPress = true;
            }
        }

        private void ButtonRegisterPatient_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm(_clinicSystem);
            registrationForm.ShowDialog();
            LoadPatients();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _clinicSystem.SaveAllData();
        }
    }
}
