using System;
using System.Drawing;
using System.Windows.Forms;

namespace Assignment09
{
    internal class RegistrationForm : Form
    {
        private readonly TextBox nameTextBox = new TextBox();
        private readonly TextBox emailTextBox = new TextBox();
        private readonly TextBox addressTextBox = new TextBox();
        private readonly RadioButton maleRadioButton = new RadioButton();
        private readonly RadioButton femaleRadioButton = new RadioButton();
        private readonly DateTimePicker dateOfBirthPicker = new DateTimePicker();
        private readonly ComboBox categoryComboBox = new ComboBox();
        private readonly CheckBox marathiCheckBox = new CheckBox();
        private readonly CheckBox hindiCheckBox = new CheckBox();
        private readonly CheckBox englishCheckBox = new CheckBox();

        public RegistrationForm()
        {
            Text = "Student Registration";
            ClientSize = new Size(430, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            AddLabel("Student Name:", 20, 20);
            AddControl(nameTextBox, 160, 18, 240);
            AddLabel("Email ID:", 20, 60);
            AddControl(emailTextBox, 160, 58, 240);

            AddLabel("Gender:", 20, 100);
            maleRadioButton.Text = "Male";
            femaleRadioButton.Text = "Female";
            AddControl(maleRadioButton, 160, 98, 75);
            AddControl(femaleRadioButton, 240, 98, 90);

            AddLabel("Date of Birth:", 20, 140);
            AddControl(dateOfBirthPicker, 160, 138, 240);

            AddLabel("Category:", 20, 180);
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Items.AddRange(new object[] { "General", "OBC", "SC", "ST", "Other" });
            AddControl(categoryComboBox, 160, 178, 240);

            AddLabel("Address:", 20, 220);
            addressTextBox.Multiline = true;
            AddControl(addressTextBox, 160, 218, 240, 55);

            AddLabel("Languages:", 20, 290);
            marathiCheckBox.Text = "Marathi";
            hindiCheckBox.Text = "Hindi";
            englishCheckBox.Text = "English";
            AddControl(marathiCheckBox, 160, 288, 80);
            AddControl(hindiCheckBox, 240, 288, 70);
            AddControl(englishCheckBox, 310, 288, 80);

            Button submitButton = new Button
            {
                Text = "Submit",
                Location = new Point(160, 330),
                Size = new Size(100, 30)
            };
            submitButton.Click += ShowRegistration;
            Controls.Add(submitButton);
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true
            });
        }

        private void AddControl(Control control, int x, int y, int width, int height = 25)
        {
            control.Location = new Point(x, y);
            control.Size = new Size(width, height);
            Controls.Add(control);
        }

        private void ShowRegistration(object? sender, EventArgs e)
        {
            string gender = maleRadioButton.Checked
                ? "Male"
                : femaleRadioButton.Checked ? "Female" : "Not specified";

            string[] languages = new[]
            {
                marathiCheckBox.Checked ? "Marathi" : null,
                hindiCheckBox.Checked ? "Hindi" : null,
                englishCheckBox.Checked ? "English" : null
            };

            MessageBox.Show(
                "Student Name: " + nameTextBox.Text + Environment.NewLine
                + "Email ID: " + emailTextBox.Text + Environment.NewLine
                + "Gender: " + gender + Environment.NewLine
                + "Date of Birth: " + dateOfBirthPicker.Text + Environment.NewLine
                + "Category: " + categoryComboBox.Text + Environment.NewLine
                + "Address: " + addressTextBox.Text + Environment.NewLine
                + "Languages Known: " + string.Join(", ", Array.FindAll(languages, item => item != null)),
                "Registration Details");
        }

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new RegistrationForm());
        }
    }
}
