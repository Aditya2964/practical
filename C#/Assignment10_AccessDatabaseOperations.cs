using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace Assignment10
{
    internal class StudentDatabaseForm : Form
    {
        private readonly TextBox rollTextBox = new TextBox();
        private readonly TextBox nameTextBox = new TextBox();
        private readonly TextBox marksTextBox = new TextBox();
        private readonly DataGridView studentsGrid = new DataGridView();
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\admin\Desktop\rcpdb.accdb;";

        public StudentDatabaseForm()
        {
            Text = "Student Database";
            ClientSize = new Size(700, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            AddLabel("Roll No:", 20, 20);
            AddControl(rollTextBox, 110, 18, 200);
            AddLabel("Name:", 20, 55);
            AddControl(nameTextBox, 110, 53, 200);
            AddLabel("Marks:", 20, 90);
            AddControl(marksTextBox, 110, 88, 200);

            AddButton("Clear", 340, 18, ClearFields);
            AddButton("Insert", 420, 18, InsertRecord);
            AddButton("Update", 500, 18, UpdateRecord);
            AddButton("Delete", 580, 18, DeleteRecord);
            AddButton("Show All", 340, 55, ShowAllRecords);
            AddButton("Search", 420, 55, SearchRecord);

            studentsGrid.Location = new Point(20, 135);
            studentsGrid.Size = new Size(660, 275);
            studentsGrid.ReadOnly = true;
            studentsGrid.AllowUserToAddRows = false;
            studentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(studentsGrid);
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

        private void AddControl(Control control, int x, int y, int width)
        {
            control.Location = new Point(x, y);
            control.Size = new Size(width, 25);
            Controls.Add(control);
        }

        private void AddButton(string text, int x, int y, EventHandler handler)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(75, 28)
            };
            button.Click += handler;
            Controls.Add(button);
        }

        private void ClearFields(object? sender, EventArgs e)
        {
            rollTextBox.Clear();
            nameTextBox.Clear();
            marksTextBox.Clear();
        }

        private void InsertRecord(object? sender, EventArgs e)
        {
            RunDatabaseAction(
                "INSERT INTO stud (roll_no, name, marks) VALUES (?, ?, ?)",
                new OleDbParameter("@roll_no", rollTextBox.Text),
                new OleDbParameter("@name", nameTextBox.Text),
                new OleDbParameter("@marks", marksTextBox.Text),
                "Record inserted successfully.");
        }

        private void UpdateRecord(object? sender, EventArgs e)
        {
            RunDatabaseAction(
                "UPDATE stud SET name = ?, marks = ? WHERE roll_no = ?",
                new OleDbParameter("@name", nameTextBox.Text),
                new OleDbParameter("@marks", marksTextBox.Text),
                new OleDbParameter("@roll_no", rollTextBox.Text),
                "Record updated successfully.");
        }

        private void DeleteRecord(object? sender, EventArgs e)
        {
            RunDatabaseAction(
                "DELETE FROM stud WHERE roll_no = ?",
                new OleDbParameter("@roll_no", rollTextBox.Text),
                "Record deleted successfully.");
        }

        private void ShowAllRecords(object? sender, EventArgs e)
        {
            LoadRecords("SELECT * FROM stud", null);
        }

        private void SearchRecord(object? sender, EventArgs e)
        {
            LoadRecords(
                "SELECT * FROM stud WHERE roll_no = ?",
                new[] { new OleDbParameter("@roll_no", rollTextBox.Text) });
        }

        private void RunDatabaseAction(
            string sql,
            OleDbParameter firstParameter,
            string successMessage)
        {
            RunDatabaseAction(sql, new[] { firstParameter }, successMessage);
        }

        private void RunDatabaseAction(
            string sql,
            OleDbParameter firstParameter,
            OleDbParameter secondParameter,
            OleDbParameter thirdParameter,
            string successMessage)
        {
            RunDatabaseAction(
                sql,
                new[] { firstParameter, secondParameter, thirdParameter },
                successMessage);
        }

        private void RunDatabaseAction(
            string sql,
            OleDbParameter[] parameters,
            string successMessage)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                using (OleDbCommand command = new OleDbCommand(sql, connection))
                {
                    command.Parameters.AddRange(parameters);
                    connection.Open();
                    int affectedRows = command.ExecuteNonQuery();
                    MessageBox.Show(
                        affectedRows > 0 ? successMessage : "No matching record was changed.",
                        "Student Database");
                }
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Database operation failed: " + ex.Message, "Database Error");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Database Error");
            }
        }

        private void LoadRecords(string sql, OleDbParameter[]? parameters)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                using (OleDbCommand command = new OleDbCommand(sql, connection))
                using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    DataTable records = new DataTable();
                    adapter.Fill(records);
                    studentsGrid.DataSource = records;
                }
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Database operation failed: " + ex.Message, "Database Error");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Database Error");
            }
        }

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StudentDatabaseForm());
        }
    }
}
