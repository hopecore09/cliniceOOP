namespace Clinice
{
    partial class AppointmentListForm
    {
        private System.ComponentModel.IContainer components = null;
        private ListView listViewAppointments;
        private Button buttonCancelAppointment;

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
            listViewAppointments = new ListView();
            buttonCancelAppointment = new Button();
            SuspendLayout();
            // 
            // listViewAppointments
            // 
            listViewAppointments.FullRowSelect = true;
            listViewAppointments.Location = new Point(12, 12);
            listViewAppointments.Name = "listViewAppointments";
            listViewAppointments.Size = new Size(646, 400);
            listViewAppointments.TabIndex = 0;
            listViewAppointments.UseCompatibleStateImageBehavior = false;
            listViewAppointments.View = View.Details;
            // Добавляем столбцы для отображения данных
            listViewAppointments.Columns.Add("Врач", 150);
            listViewAppointments.Columns.Add("Кабинет", 100);
            listViewAppointments.Columns.Add("Дата и время", 200);
            listViewAppointments.Columns.Add("Специализация", 200);
            // 
            // buttonCancelAppointment
            // 
            buttonCancelAppointment.Location = new Point(12, 419);
            buttonCancelAppointment.Name = "buttonCancelAppointment";
            buttonCancelAppointment.Size = new Size(150, 30);
            buttonCancelAppointment.TabIndex = 1;
            buttonCancelAppointment.Text = "Отменить запись";
            buttonCancelAppointment.UseVisualStyleBackColor = true;
            buttonCancelAppointment.Click += buttonCancelAppointment_Click;
            // 
            // AppointmentListForm
            // 
            ClientSize = new Size(784, 461);
            Controls.Add(buttonCancelAppointment);
            Controls.Add(listViewAppointments);
            Name = "AppointmentListForm";
            Text = "Записи пациента";
            ResumeLayout(false);
        }
    }
}
