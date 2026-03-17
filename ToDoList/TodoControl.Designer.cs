namespace ToDoList
{
    partial class TodoControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTsks = new Label();
            lblDueDate = new Label();
            lblTitle = new Label();
            btnDone = new Button();
            SuspendLayout();
            // 
            // lblTsks
            // 
            lblTsks.AutoSize = true;
            lblTsks.Location = new Point(63, 69);
            lblTsks.Name = "lblTsks";
            lblTsks.Size = new Size(98, 25);
            lblTsks.TabIndex = 0;
            lblTsks.Text = "Todo Tasks";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Location = new Point(63, 23);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(86, 25);
            lblDueDate.TabIndex = 1;
            lblDueDate.Text = "Due Date";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(63, 111);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(42, 25);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Test";
            // 
            // btnDone
            // 
            btnDone.Location = new Point(279, 14);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(112, 34);
            btnDone.TabIndex = 2;
            btnDone.Text = "Mark Done";
            btnDone.UseVisualStyleBackColor = true;
            btnDone.Click += btnDone_Click;
            // 
            // TodoControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblTitle);
            Controls.Add(btnDone);
            Controls.Add(lblDueDate);
            Controls.Add(lblTsks);
            Name = "TodoControl";
            Size = new Size(448, 171);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTsks;
        private Label lblDueDate;
        private Label lblTitle;
        private Button btnDone;
    }
}
