using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class TodoControl : UserControl
    {
        public event EventHandler OnDone;

        public TodoControl()
        {
            InitializeComponent();
        }

        public void SetTodo(string title, DateTime dueDate)
        {
            lblTitle.Text = title;
            lblDueDate.Text = dueDate.ToShortDateString();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            OnDone?.Invoke(this, EventArgs.Empty);
        }
    }
}