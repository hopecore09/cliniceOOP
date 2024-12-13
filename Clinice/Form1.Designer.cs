namespace Clinice
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel mainMenuPanel;
        private System.Windows.Forms.Panel patientsPanel;
        private System.Windows.Forms.Panel makeAppointmentPanel;
        private System.Windows.Forms.Panel registerPatientPanel;
        private System.Windows.Forms.Button buttonPatients;
        private System.Windows.Forms.Button buttonAppointments;
        private System.Windows.Forms.Button buttonRegisterPatient;
        private System.Windows.Forms.Button buttonBackToMenuFromPatients;
        private System.Windows.Forms.Button buttonBackToMenuFromAppointments;
        private System.Windows.Forms.Button buttonBackToMenuFromRegister;
        private System.Windows.Forms.DataGridView patientsGridView;
        private System.Windows.Forms.DataGridView appointmentsGridView;
        private System.Windows.Forms.Button buttonViewHistory;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Button buttonSearchPatient;
        private System.Windows.Forms.TextBox searchPatientTextBox;
        private System.Windows.Forms.ComboBox doctorTypeComboBox;
        private System.Windows.Forms.Button buttonSearchDoctor;
        private System.Windows.Forms.Button buttonMakeAppointment;
        private System.Windows.Forms.TextBox firstNameRegisterTextBox;
        private System.Windows.Forms.TextBox lastNameRegisterTextBox;
        private System.Windows.Forms.TextBox addressRegisterTextBox;
        private System.Windows.Forms.DateTimePicker birthDateRegisterPicker;
        private System.Windows.Forms.Button buttonSubmitRegisterPatient;
        private System.Windows.Forms.Button deleteAppointmentButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            mainMenuPanel = new Panel();
            buttonRegisterPatient = new Button();
            buttonPatients = new Button();
            buttonAppointments = new Button();
            patientsPanel = new Panel();
            deleteAppointmentButton = new Button();
            patientsGridView = new DataGridView();
            buttonViewHistory = new Button();
            buttonSearch = new Button();
            searchTextBox = new TextBox();
            buttonBackToMenuFromPatients = new Button();
            makeAppointmentPanel = new Panel();
            buttonSearchPatient = new Button();
            searchPatientTextBox = new TextBox();
            doctorTypeComboBox = new ComboBox();
            buttonSearchDoctor = new Button();
            appointmentsGridView = new DataGridView();
            buttonMakeAppointment = new Button();
            buttonBackToMenuFromAppointments = new Button();
            registerPatientPanel = new Panel();
            firstNameRegisterTextBox = new TextBox();
            lastNameRegisterTextBox = new TextBox();
            addressRegisterTextBox = new TextBox();
            birthDateRegisterPicker = new DateTimePicker();
            buttonSubmitRegisterPatient = new Button();
            buttonBackToMenuFromRegister = new Button();
            mainMenuPanel.SuspendLayout();
            patientsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)patientsGridView).BeginInit();
            makeAppointmentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGridView).BeginInit();
            registerPatientPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuPanel
            // 
            mainMenuPanel.Controls.Add(buttonRegisterPatient);
            mainMenuPanel.Controls.Add(buttonPatients);
            mainMenuPanel.Controls.Add(buttonAppointments);
            mainMenuPanel.Location = new Point(12, 12);
            mainMenuPanel.Name = "mainMenuPanel";
            mainMenuPanel.Size = new Size(989, 790);
            mainMenuPanel.TabIndex = 0;
            // 
            // buttonRegisterPatient
            // 
            buttonRegisterPatient.Location = new Point(397, 189);
            buttonRegisterPatient.Name = "buttonRegisterPatient";
            buttonRegisterPatient.Size = new Size(214, 95);
            buttonRegisterPatient.TabIndex = 0;
            buttonRegisterPatient.Text = "Регистрация пациента";
            buttonRegisterPatient.UseVisualStyleBackColor = true;
            buttonRegisterPatient.Click += ButtonRegisterPatient_Click;
            // 
            // buttonPatients
            // 
            buttonPatients.Location = new Point(397, 290);
            buttonPatients.Name = "buttonPatients";
            buttonPatients.Size = new Size(214, 95);
            buttonPatients.TabIndex = 1;
            buttonPatients.Text = "Пациенты";
            buttonPatients.UseVisualStyleBackColor = true;
            buttonPatients.Click += ButtonPatients_Click;
            // 
            // buttonAppointments
            // 
            buttonAppointments.Location = new Point(397, 391);
            buttonAppointments.Name = "buttonAppointments";
            buttonAppointments.Size = new Size(214, 95);
            buttonAppointments.TabIndex = 2;
            buttonAppointments.Text = "Запись на приём";
            buttonAppointments.UseVisualStyleBackColor = true;
            buttonAppointments.Click += ButtonAppointments_Click;
            // 
            // patientsPanel
            // 
            patientsPanel.Controls.Add(deleteAppointmentButton);
            patientsPanel.Controls.Add(patientsGridView);
            patientsPanel.Controls.Add(buttonViewHistory);
            patientsPanel.Controls.Add(buttonSearch);
            patientsPanel.Controls.Add(searchTextBox);
            patientsPanel.Controls.Add(buttonBackToMenuFromPatients);
            patientsPanel.Location = new Point(12, 12);
            patientsPanel.Name = "patientsPanel";
            patientsPanel.Size = new Size(1500, 1031);
            patientsPanel.TabIndex = 1;
            patientsPanel.Visible = false;
            // 
            // deleteAppointmentButton
            // 
            deleteAppointmentButton.Location = new Point(766, 290);
            deleteAppointmentButton.Name = "deleteAppointmentButton";
            deleteAppointmentButton.Size = new Size(150, 50);
            deleteAppointmentButton.TabIndex = 10;
            deleteAppointmentButton.Text = "Удалить запись";
            deleteAppointmentButton.UseVisualStyleBackColor = true;
            deleteAppointmentButton.Click += DeleteAppointmentButton_Click;
            // 
            // patientsGridView
            // 
            patientsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            patientsGridView.Location = new Point(20, 64);
            patientsGridView.Name = "patientsGridView";
            patientsGridView.RowHeadersWidth = 51;
            patientsGridView.Size = new Size(660, 712);
            patientsGridView.TabIndex = 0;
            patientsGridView.CellDoubleClick += PatientsGridView_CellDoubleClick;
            // 
            // buttonViewHistory
            // 
            buttonViewHistory.Location = new Point(766, 234);
            buttonViewHistory.Name = "buttonViewHistory";
            buttonViewHistory.Size = new Size(150, 50);
            buttonViewHistory.TabIndex = 1;
            buttonViewHistory.Text = "Просмотреть историю";
            buttonViewHistory.UseVisualStyleBackColor = true;
            buttonViewHistory.Click += ButtonViewHistory_Click;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(766, 12);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(150, 50);
            buttonSearch.TabIndex = 2;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += ButtonSearch_Click;
            // 
            // searchTextBox
            // 
            searchTextBox.Location = new Point(20, 20);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(660, 27);
            searchTextBox.TabIndex = 7;
            searchTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // buttonBackToMenuFromPatients
            // 
            buttonBackToMenuFromPatients.Location = new Point(766, 726);
            buttonBackToMenuFromPatients.Name = "buttonBackToMenuFromPatients";
            buttonBackToMenuFromPatients.Size = new Size(150, 50);
            buttonBackToMenuFromPatients.TabIndex = 8;
            buttonBackToMenuFromPatients.Text = "Назад";
            buttonBackToMenuFromPatients.UseVisualStyleBackColor = true;
            buttonBackToMenuFromPatients.Click += ButtonBackToMenuFromPatients_Click;
            // 
            // makeAppointmentPanel
            // 
            makeAppointmentPanel.Controls.Add(buttonSearchPatient);
            makeAppointmentPanel.Controls.Add(searchPatientTextBox);
            makeAppointmentPanel.Controls.Add(doctorTypeComboBox);
            makeAppointmentPanel.Controls.Add(buttonSearchDoctor);
            makeAppointmentPanel.Controls.Add(appointmentsGridView);
            makeAppointmentPanel.Controls.Add(buttonMakeAppointment);
            makeAppointmentPanel.Controls.Add(buttonBackToMenuFromAppointments);
            makeAppointmentPanel.Location = new Point(12, 12);
            makeAppointmentPanel.Name = "makeAppointmentPanel";
            makeAppointmentPanel.Size = new Size(992, 776);
            makeAppointmentPanel.TabIndex = 2;
            makeAppointmentPanel.Visible = false;
            // 
            // buttonSearchPatient
            // 
            buttonSearchPatient.Location = new Point(588, 3);
            buttonSearchPatient.Name = "buttonSearchPatient";
            buttonSearchPatient.Size = new Size(150, 50);
            buttonSearchPatient.TabIndex = 0;
            buttonSearchPatient.Text = "Поиск пациента";
            buttonSearchPatient.UseVisualStyleBackColor = true;
            buttonSearchPatient.Click += ButtonSearchPatient_Click;
            // 
            // searchPatientTextBox
            // 
            searchPatientTextBox.Location = new Point(8, 15);
            searchPatientTextBox.Name = "searchPatientTextBox";
            searchPatientTextBox.Size = new Size(565, 27);
            searchPatientTextBox.TabIndex = 12;
            // 
            // doctorTypeComboBox
            // 
            doctorTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            doctorTypeComboBox.FormattingEnabled = true;
            doctorTypeComboBox.Location = new Point(588, 123);
            doctorTypeComboBox.Name = "doctorTypeComboBox";
            doctorTypeComboBox.Size = new Size(150, 28);
            doctorTypeComboBox.TabIndex = 13;
            doctorTypeComboBox.Visible = false;
            // 
            // buttonSearchDoctor
            // 
            buttonSearchDoctor.Location = new Point(588, 67);
            buttonSearchDoctor.Name = "buttonSearchDoctor";
            buttonSearchDoctor.Size = new Size(150, 50);
            buttonSearchDoctor.TabIndex = 14;
            buttonSearchDoctor.Text = "Поиск врача";
            buttonSearchDoctor.UseVisualStyleBackColor = true;
            buttonSearchDoctor.Visible = false;
            buttonSearchDoctor.Click += ButtonSearchDoctor_Click;
            // 
            // appointmentsGridView
            // 
            appointmentsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            appointmentsGridView.Location = new Point(8, 54);
            appointmentsGridView.Name = "appointmentsGridView";
            appointmentsGridView.RowHeadersWidth = 51;
            appointmentsGridView.Size = new Size(565, 640);
            appointmentsGridView.TabIndex = 0;
            appointmentsGridView.CellDoubleClick += AppointmentsGridView_CellClick;
            // 
            // buttonMakeAppointment
            // 
            buttonMakeAppointment.Location = new Point(744, 3);
            buttonMakeAppointment.Name = "buttonMakeAppointment";
            buttonMakeAppointment.Size = new Size(150, 50);
            buttonMakeAppointment.TabIndex = 15;
            buttonMakeAppointment.Text = "Записать на приём";
            buttonMakeAppointment.UseVisualStyleBackColor = true;
            buttonMakeAppointment.Click += ButtonMakeAppointment_Click;
            // 
            // buttonBackToMenuFromAppointments
            // 
            buttonBackToMenuFromAppointments.Location = new Point(632, 644);
            buttonBackToMenuFromAppointments.Name = "buttonBackToMenuFromAppointments";
            buttonBackToMenuFromAppointments.Size = new Size(150, 50);
            buttonBackToMenuFromAppointments.TabIndex = 16;
            buttonBackToMenuFromAppointments.Text = "Назад";
            buttonBackToMenuFromAppointments.UseVisualStyleBackColor = true;
            buttonBackToMenuFromAppointments.Click += ButtonBackToMenuFromAppointments_Click;
            // 
            // registerPatientPanel
            // 
            registerPatientPanel.Controls.Add(firstNameRegisterTextBox);
            registerPatientPanel.Controls.Add(lastNameRegisterTextBox);
            registerPatientPanel.Controls.Add(addressRegisterTextBox);
            registerPatientPanel.Controls.Add(birthDateRegisterPicker);
            registerPatientPanel.Controls.Add(buttonSubmitRegisterPatient);
            registerPatientPanel.Controls.Add(buttonBackToMenuFromRegister);
            registerPatientPanel.Location = new Point(12, 12);
            registerPatientPanel.Name = "registerPatientPanel";
            registerPatientPanel.Size = new Size(976, 776);
            registerPatientPanel.TabIndex = 3;
            registerPatientPanel.Visible = false;
            // 
            // firstNameRegisterTextBox
            // 
            firstNameRegisterTextBox.Location = new Point(12, 57);
            firstNameRegisterTextBox.Name = "firstNameRegisterTextBox";
            firstNameRegisterTextBox.PlaceholderText = "Имя";
            firstNameRegisterTextBox.Size = new Size(200, 27);
            firstNameRegisterTextBox.TabIndex = 0;
            // 
            // lastNameRegisterTextBox
            // 
            lastNameRegisterTextBox.Location = new Point(12, 90);
            lastNameRegisterTextBox.Name = "lastNameRegisterTextBox";
            lastNameRegisterTextBox.PlaceholderText = "Фамилия";
            lastNameRegisterTextBox.Size = new Size(200, 27);
            lastNameRegisterTextBox.TabIndex = 1;
            // 
            // addressRegisterTextBox
            // 
            addressRegisterTextBox.Location = new Point(12, 124);
            addressRegisterTextBox.Name = "addressRegisterTextBox";
            addressRegisterTextBox.PlaceholderText = "Адрес";
            addressRegisterTextBox.Size = new Size(200, 27);
            addressRegisterTextBox.TabIndex = 2;
            // 
            // birthDateRegisterPicker
            // 
            birthDateRegisterPicker.Location = new Point(12, 160);
            birthDateRegisterPicker.Name = "birthDateRegisterPicker";
            birthDateRegisterPicker.Size = new Size(200, 27);
            birthDateRegisterPicker.TabIndex = 3;
            // 
            // buttonSubmitRegisterPatient
            // 
            buttonSubmitRegisterPatient.Location = new Point(12, 193);
            buttonSubmitRegisterPatient.Name = "buttonSubmitRegisterPatient";
            buttonSubmitRegisterPatient.Size = new Size(200, 29);
            buttonSubmitRegisterPatient.TabIndex = 4;
            buttonSubmitRegisterPatient.Text = "Зарегистрировать пациента";
            buttonSubmitRegisterPatient.UseVisualStyleBackColor = true;
            buttonSubmitRegisterPatient.Click += ButtonSubmitRegisterPatient_Click;
            // 
            // buttonBackToMenuFromRegister
            // 
            buttonBackToMenuFromRegister.Location = new Point(766, 588);
            buttonBackToMenuFromRegister.Name = "buttonBackToMenuFromRegister";
            buttonBackToMenuFromRegister.Size = new Size(150, 50);
            buttonBackToMenuFromRegister.TabIndex = 5;
            buttonBackToMenuFromRegister.Text = "Назад";
            buttonBackToMenuFromRegister.UseVisualStyleBackColor = true;
            buttonBackToMenuFromRegister.Click += ButtonBackToMenuFromRegister_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(1000, 800);
            Controls.Add(mainMenuPanel);
            Controls.Add(patientsPanel);
            Controls.Add(makeAppointmentPanel);
            Controls.Add(registerPatientPanel);
            Name = "Form1";
            Text = "Автоматизированое рабочее место";
            mainMenuPanel.ResumeLayout(false);
            patientsPanel.ResumeLayout(false);
            patientsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)patientsGridView).EndInit();
            makeAppointmentPanel.ResumeLayout(false);
            makeAppointmentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGridView).EndInit();
            registerPatientPanel.ResumeLayout(false);
            registerPatientPanel.PerformLayout();
            ResumeLayout(false);
        }
    }
}
