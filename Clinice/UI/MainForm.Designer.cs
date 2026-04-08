namespace Clinice
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel patientsPanel;
        private ListView listViewPatients;
        private TextBox searchTextBox;
        private Button buttonSearchPatient;
        private TextBox searchPatientTextBox;
        private Button buttonSearchDoctor;
        private ContextMenuStrip contextMenuStripPatients;
        private ToolStripMenuItem viewHistoryToolStripMenuItem;
        private ToolStripMenuItem makeAppointmentToolStripMenuItem;
        private ToolStripMenuItem viewAppointmentsToolStripMenuItem;
        private ToolStripMenuItem deletePatientToolStripMenuItem;
        private Button buttonRegisterPatient;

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
            components = new System.ComponentModel.Container();
            patientsPanel = new Panel();
            listViewPatients = new ListView();
            searchTextBox = new TextBox();
            buttonRegisterPatient = new Button();
            buttonSearchPatient = new Button();
            searchPatientTextBox = new TextBox();
            buttonSearchDoctor = new Button();
            contextMenuStripPatients = new ContextMenuStrip(components);
            viewHistoryToolStripMenuItem = new ToolStripMenuItem();
            makeAppointmentToolStripMenuItem = new ToolStripMenuItem();
            viewAppointmentsToolStripMenuItem = new ToolStripMenuItem();
            deletePatientToolStripMenuItem = new ToolStripMenuItem();
            patientsPanel.SuspendLayout();
            contextMenuStripPatients.SuspendLayout();
            SuspendLayout();
            // 
            // patientsPanel
            // 
            patientsPanel.Controls.Add(listViewPatients);
            patientsPanel.Controls.Add(searchTextBox);
            patientsPanel.Controls.Add(buttonRegisterPatient);
            patientsPanel.Font = new Font("Arial", 12F);
            patientsPanel.Location = new Point(12, 12);
            patientsPanel.Name = "patientsPanel";
            patientsPanel.Size = new Size(2000, 1200);
            patientsPanel.TabIndex = 1;
            // 
            // listViewPatients
            // 
            listViewPatients.Font = new Font("Arial", 12F);
            listViewPatients.FullRowSelect = true;
            listViewPatients.GridLines = true;
            listViewPatients.Location = new Point(20, 80);
            listViewPatients.MultiSelect = false;
            listViewPatients.Name = "listViewPatients";
            listViewPatients.Size = new Size(1200, 841);
            listViewPatients.TabIndex = 0;
            listViewPatients.UseCompatibleStateImageBehavior = false;
            listViewPatients.View = View.Details;
            listViewPatients.MouseClick += ListViewPatients_MouseClick;
            listViewPatients.ColumnClick += new ColumnClickEventHandler(ListViewPatients_ColumnClick);
            listViewPatients.Columns.Add("ФИО", 375);
            listViewPatients.Columns.Add("Дата рождения", 180);
            listViewPatients.Columns.Add("Пол", 110);
            listViewPatients.Columns.Add("Адрес", 310);
            listViewPatients.Columns.Add("Телефон", 210);
            listViewPatients.FullRowSelect = true;
            listViewPatients.GridLines = true;
            listViewPatients.MultiSelect = false;
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Arial", 12F);
            searchTextBox.Location = new Point(20, 20);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Поиск...";
            searchTextBox.Size = new Size(1200, 30);
            searchTextBox.TabIndex = 7;
            searchTextBox.Enter += searchTextBox_Enter;
            searchTextBox.KeyDown += searchTextBox_KeyDown;
            searchTextBox.Leave += searchTextBox_Leave;
            // 
            // buttonRegisterPatient
            // 
            buttonRegisterPatient.Font = new Font("Arial", 12F);
            buttonRegisterPatient.Location = new Point(1260, 20);
            buttonRegisterPatient.Name = "buttonRegisterPatient";
            buttonRegisterPatient.Size = new Size(250, 50);
            buttonRegisterPatient.TabIndex = 8;
            buttonRegisterPatient.Text = "Регистрация пациента";
            buttonRegisterPatient.UseVisualStyleBackColor = true;
            buttonRegisterPatient.Click += ButtonRegisterPatient_Click;
            // 
            // buttonSearchPatient
            // 
            buttonSearchPatient.Location = new Point(0, 0);
            buttonSearchPatient.Name = "buttonSearchPatient";
            buttonSearchPatient.Size = new Size(75, 23);
            buttonSearchPatient.TabIndex = 0;
            // 
            // searchPatientTextBox
            // 
            searchPatientTextBox.Location = new Point(0, 0);
            searchPatientTextBox.Name = "searchPatientTextBox";
            searchPatientTextBox.Size = new Size(100, 27);
            searchPatientTextBox.TabIndex = 0;
            // 
            // buttonSearchDoctor
            // 
            buttonSearchDoctor.Location = new Point(0, 0);
            buttonSearchDoctor.Name = "buttonSearchDoctor";
            buttonSearchDoctor.Size = new Size(75, 23);
            buttonSearchDoctor.TabIndex = 0;
            // 
            // contextMenuStripPatients
            // 
            contextMenuStripPatients.ImageScalingSize = new Size(20, 20);
            contextMenuStripPatients.Items.AddRange(new ToolStripItem[] { viewHistoryToolStripMenuItem, makeAppointmentToolStripMenuItem, viewAppointmentsToolStripMenuItem, deletePatientToolStripMenuItem });
            contextMenuStripPatients.Name = "contextMenuStripPatients";
            contextMenuStripPatients.Size = new Size(312, 100);
            contextMenuStripPatients.ItemClicked += contextMenuStripPatients_ItemClicked;
            // 
            // viewHistoryToolStripMenuItem
            // 
            viewHistoryToolStripMenuItem.Name = "viewHistoryToolStripMenuItem";
            viewHistoryToolStripMenuItem.Size = new Size(311, 24);
            viewHistoryToolStripMenuItem.Text = "Посмотреть историю посещений";
            // 
            // makeAppointmentToolStripMenuItem
            // 
            makeAppointmentToolStripMenuItem.Name = "makeAppointmentToolStripMenuItem";
            makeAppointmentToolStripMenuItem.Size = new Size(311, 24);
            makeAppointmentToolStripMenuItem.Text = "Записать на приём";
            // 
            // viewAppointmentsToolStripMenuItem
            // 
            viewAppointmentsToolStripMenuItem.Name = "viewAppointmentsToolStripMenuItem";
            viewAppointmentsToolStripMenuItem.Size = new Size(311, 24);
            viewAppointmentsToolStripMenuItem.Text = "Посмотреть записи";
            // 
            // deletePatientToolStripMenuItem
            // 
            deletePatientToolStripMenuItem.Name = "deletePatientToolStripMenuItem";
            deletePatientToolStripMenuItem.Size = new Size(311, 24);
            deletePatientToolStripMenuItem.Text = "Удалить пациента";
            // 
            // Form1
            // 
            ClientSize = new Size(1924, 1055);
            Controls.Add(patientsPanel);
            Name = "Form1";
            Text = "Автоматизированное рабочее место";
            WindowState = FormWindowState.Maximized; 
            FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            patientsPanel.ResumeLayout(false);
            patientsPanel.PerformLayout();
            contextMenuStripPatients.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
