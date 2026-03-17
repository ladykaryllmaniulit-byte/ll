namespace pacho_ang_data
{
    partial class Dashboard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStudentRegister = new Button();
            btnStudentList = new Button();
            SuspendLayout();
            // 
            // btnStudentRegister
            // 
            btnStudentRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStudentRegister.Location = new Point(160, 156);
            btnStudentRegister.Name = "btnStudentRegister";
            btnStudentRegister.Size = new Size(246, 72);
            btnStudentRegister.TabIndex = 0;
            btnStudentRegister.Text = "REGISTER STUDENT";
            btnStudentRegister.UseVisualStyleBackColor = true;
            // 
            // btnStudentList
            // 
            btnStudentList.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStudentList.Location = new Point(412, 156);
            btnStudentList.Name = "btnStudentList";
            btnStudentList.Size = new Size(245, 72);
            btnStudentList.TabIndex = 1;
            btnStudentList.Text = "STUDENT LIST";
            btnStudentList.UseVisualStyleBackColor = true;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.IndianRed;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudentList);
            Controls.Add(btnStudentRegister);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnStudentRegister;
        private Button btnStudentList;
    }
}