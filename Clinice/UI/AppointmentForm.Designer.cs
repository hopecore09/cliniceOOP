namespace Clinice
{
    partial class AppointmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox doctorTypeComboBox;
        private Button buttonSearchDoctor;
        private ListView listViewAppointments;
        private Button buttonMakeAppointment;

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
            doctorTypeComboBox = new ComboBox();
            buttonSearchDoctor = new Button();
            listViewAppointments = new ListView();
            buttonMakeAppointment = new Button();
            SuspendLayout();
            // 
            // doctorTypeComboBox
            // 
            doctorTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            doctorTypeComboBox.FormattingEnabled = true;
            doctorTypeComboBox.Location = new Point(12, 12);
            doctorTypeComboBox.Name = "doctorTypeComboBox";
            doctorTypeComboBox.Size = new Size(200, 28);
            doctorTypeComboBox.TabIndex = 0;
            // 
            // buttonSearchDoctor
            // 
            buttonSearchDoctor.Location = new Point(230, 12);
            buttonSearchDoctor.Name = "buttonSearchDoctor";
            buttonSearchDoctor.Size = new Size(150, 28);
            buttonSearchDoctor.TabIndex = 1;
            buttonSearchDoctor.Text = "Поиск врача";
            buttonSearchDoctor.UseVisualStyleBackColor = true;
            buttonSearchDoctor.Click += ButtonSearchDoctor_Click;
            // 
            // listViewAppointments
            // 
            listViewAppointments.FullRowSelect = true;
            listViewAppointments.GridLines = true;
            listViewAppointments.Location = new Point(12, 54);
            listViewAppointments.MultiSelect = false;
            listViewAppointments.Name = "listViewAppointments";
            listViewAppointments.Size = new Size(601, 349);
            listViewAppointments.TabIndex = 2;
            listViewAppointments.UseCompatibleStateImageBehavior = false;
            listViewAppointments.View = View.Details;
            listViewAppointments.Columns.Add("Имя врача", 200);
            listViewAppointments.Columns.Add("Кабинет", 120);
            listViewAppointments.Columns.Add("Время записи", 270);

            // 
            // buttonMakeAppointment
            // 
            buttonMakeAppointment.Location = new Point(400, 12);
            buttonMakeAppointment.Name = "buttonMakeAppointment";
            buttonMakeAppointment.Size = new Size(213, 28);
            buttonMakeAppointment.TabIndex = 3;
            buttonMakeAppointment.Text = "Записать на приём";
            buttonMakeAppointment.UseVisualStyleBackColor = true;
            buttonMakeAppointment.Click += ButtonMakeAppointment_Click;
            // 
            // AppointmentForm
            // 
            ClientSize = new Size(726, 415);
            Controls.Add(buttonMakeAppointment);
            Controls.Add(listViewAppointments);
            Controls.Add(buttonSearchDoctor);
            Controls.Add(doctorTypeComboBox);
            Name = "AppointmentForm";
            Text = "Запись на приём";
            ResumeLayout(false);
        }
    }
}
