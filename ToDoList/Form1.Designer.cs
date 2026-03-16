
namespace ToDoList
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            lblTask = new Label();
            txtTask = new TextBox();
            lblDate = new Label();
            txtDate = new TextBox();
            btnClear = new Button();
            btnAdd = new Button();
            lstTasks = new ListBox();
            grpCreate = new GroupBox();
            groupBox1 = new GroupBox();
            grpTasks = new GroupBox();
            grpCreate.SuspendLayout();
            grpTasks.SuspendLayout();
            SuspendLayout();
            // 
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Location = new Point(20, 31);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(53, 25);
            lblTask.TabIndex = 0;
            lblTask.Text = "Tasks";
            // 
            // txtTask
            // 
            txtTask.Location = new Point(123, 25);
            txtTask.Name = "txtTask";
            txtTask.Size = new Size(150, 31);
            txtTask.TabIndex = 1;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(20, 68);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(86, 25);
            lblDate.TabIndex = 2;
            lblDate.Text = "Due Date";
            lblDate.Click += lblDate_Click;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(123, 62);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(150, 31);
            txtDate.TabIndex = 3;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(104, 118);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(238, 118);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lstTasks
            // 
            lstTasks.FormattingEnabled = true;
            lstTasks.Items.AddRange(new object[] { "Cool thing", "Cooler Thing", "Make Jesse Toast" });
            lstTasks.Location = new Point(10, 42);
            lstTasks.Name = "lstTasks";
            lstTasks.Size = new Size(322, 229);
            lstTasks.TabIndex = 6;
            lstTasks.SelectedIndexChanged += lstTasks_SelectedIndexChanged;
            // 
            // grpCreate
            // 
            grpCreate.Controls.Add(txtTask);
            grpCreate.Controls.Add(txtDate);
            grpCreate.Controls.Add(groupBox1);
            grpCreate.Controls.Add(lblTask);
            grpCreate.Controls.Add(lblDate);
            grpCreate.Location = new Point(2, 0);
            grpCreate.Name = "grpCreate";
            grpCreate.Size = new Size(348, 110);
            grpCreate.TabIndex = 7;
            grpCreate.TabStop = false;
            grpCreate.Text = "Create Tasks";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(527, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(37, 119);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // grpTasks
            // 
            grpTasks.Controls.Add(lstTasks);
            grpTasks.Location = new Point(12, 158);
            grpTasks.Name = "grpTasks";
            grpTasks.Size = new Size(338, 287);
            grpTasks.TabIndex = 8;
            grpTasks.TabStop = false;
            grpTasks.Text = "Tasks To Do";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 450);
            Controls.Add(grpTasks);
            Controls.Add(grpCreate);
            Controls.Add(btnAdd);
            Controls.Add(btnClear);
            Name = "Form1";
            Text = "Form1";
            grpCreate.ResumeLayout(false);
            grpCreate.PerformLayout();
            grpTasks.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void lblDate_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label lblTask;
        private TextBox txtTask;
        private Label lblDate;
        private TextBox txtDate;
        private Button btnClear;
        private Button btnAdd;
        private ListBox lstTasks;
        private GroupBox grpCreate;
        private GroupBox groupBox1;
        private GroupBox grpTasks;
    }
}
