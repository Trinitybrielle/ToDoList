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

                string taskEntry = $"{taskCount} - {txtDate.Text} - {txtTask.Text}";


                lstTasks.Items.Add(taskEntry);


                taskCount++;


                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please enter both a task and a date.");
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


        private void lstTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstTasks.SelectedIndex != -1)
            {
                lstTasks.Items.RemoveAt(lstTasks.SelectedIndex);
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtTask.Text = string.Empty; //""
            txtDate.Text = string.Empty;
        }
    }
}
