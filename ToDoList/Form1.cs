using System;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class Form1 : Form
    {

        private int taskCount = 1;

        public Form1()
        {
            InitializeComponent();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txtTask.Text) && !string.IsNullOrWhiteSpace(txtDate.Text))
            {
                TodoControl controlToAdd = new TodoControl();
                DateTime validDate;

                if (DateTime.TryParse(txtDate.Text, out validDate))
                {
                    controlToAdd.SetTodo(txtTask.Text, validDate);
                    controlToAdd.OnDone += ControlToAdd_OnDone;

                    flpTasks.Controls.Add(controlToAdd);
                    
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Invalid Date, Please enter a valid date.");
                }


            }
            else
            {
                MessageBox.Show("Please enter both a task and a date.");
            }
        }

        private void ControlToAdd_OnDone(object? sender, EventArgs e)
        {
            if (sender != null && sender is Control)
            {
                flpTasks.Controls.Remove((Control)sender);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }


        private void ClearInputs()
        {
            txtTask.Clear();
            txtDate.Clear();
            txtTask.Focus();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtTask.Text = string.Empty; //""
            txtDate.Text = string.Empty;
        }
    }
}
