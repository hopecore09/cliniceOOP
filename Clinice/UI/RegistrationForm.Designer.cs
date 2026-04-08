namespace Clinice
{
    partial class RegistrationForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox fullNameTextBox;
        private DateTimePicker birthDatePicker;
        private ComboBox genderComboBox;
        private TextBox addressTextBox;
        private TextBox phoneNumberTextBox;
        private Button registerButton;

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
            fullNameTextBox = new TextBox();
            birthDatePicker = new DateTimePicker();
            genderComboBox = new ComboBox();
            addressTextBox = new TextBox();
            phoneNumberTextBox = new TextBox();
            registerButton = new Button();
            SuspendLayout();
            // 
            // fullNameTextBox
            // 
            fullNameTextBox.Location = new Point(12, 12);
            fullNameTextBox.Name = "fullNameTextBox";
            fullNameTextBox.PlaceholderText = "Полное имя";
            fullNameTextBox.Size = new Size(200, 27);
            fullNameTextBox.TabIndex = 0;
            // 
            // birthDatePicker
            // 
            birthDatePicker.Location = new Point(12, 50);
            birthDatePicker.Name = "birthDatePicker";
            birthDatePicker.Size = new Size(200, 27);
            birthDatePicker.TabIndex = 1;
            // 
            // genderComboBox
            // 
            genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genderComboBox.Items.AddRange(new object[] { "Мужской", "Женский" });
            genderComboBox.Location = new Point(12, 90);
            genderComboBox.Name = "genderComboBox";
            genderComboBox.Size = new Size(200, 28);
            genderComboBox.TabIndex = 2;
            // 
            // addressTextBox
            // 
            addressTextBox.Location = new Point(12, 130);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.PlaceholderText = "Адрес проживания";
            addressTextBox.Size = new Size(200, 27);
            addressTextBox.TabIndex = 3;
            // 
            // phoneNumberTextBox
            // 
            phoneNumberTextBox.Location = new Point(12, 170);
            phoneNumberTextBox.Name = "phoneNumberTextBox";
            phoneNumberTextBox.PlaceholderText = "Номер телефона";
            phoneNumberTextBox.Size = new Size(200, 27);
            phoneNumberTextBox.TabIndex = 4;
            // 
            // registerButton
            // 
            registerButton.Location = new Point(12, 210);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(200, 29);
            registerButton.TabIndex = 5;
            registerButton.Text = "Зарегистрировать";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 336);
            Controls.Add(fullNameTextBox);
            Controls.Add(birthDatePicker);
            Controls.Add(genderComboBox);
            Controls.Add(addressTextBox);
            Controls.Add(phoneNumberTextBox);
            Controls.Add(registerButton);
            Name = "RegistrationForm";
            Text = "Регистрация пациента";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
