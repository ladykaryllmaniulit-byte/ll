namespace pacho_ang_data
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStudentRegister = new Button();
            btnStudentList = new Button();
            SuspendLayout();
            // 
            // btnStudentRegister
            // 
            btnStudentRegister.BackColor = Color.MediumPurple;
            btnStudentRegister.BackgroundImage = Properties.Resources.images;
            btnStudentRegister.BackgroundImageLayout = ImageLayout.Stretch;
            btnStudentRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStudentRegister.Location = new Point(161, 199);
            btnStudentRegister.Name = "btnStudentRegister";
            btnStudentRegister.Size = new Size(246, 72);
            btnStudentRegister.TabIndex = 1;
            btnStudentRegister.Text = "REGISTER STUDENT";
            btnStudentRegister.UseVisualStyleBackColor = false;
            btnStudentRegister.Click += btnStudentRegister_Click;
            // 
            // btnStudentList
            // 
            btnStudentList.BackColor = Color.Lavender;
            btnStudentList.BackgroundImage = Properties.Resources.images;
            btnStudentList.BackgroundImageLayout = ImageLayout.Stretch;
            btnStudentList.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStudentList.Location = new Point(431, 199);
            btnStudentList.Name = "btnStudentList";
            btnStudentList.Size = new Size(245, 72);
            btnStudentList.TabIndex = 2;
            btnStudentList.Text = "STUDENT LIST";
            btnStudentList.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            BackgroundImage = Properties.Resources.geometric_dark_background_with_gradient_shapes_composition_good_for_posters_design_illustration_vector;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudentList);
            Controls.Add(btnStudentRegister);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnStudentRegister;
        private Button btnStudentList;
    }
}
