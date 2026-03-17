namespace pacho_ang_data
{
    partial class RegisterStudent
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            button1 = new Button();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(125, 59);
            label1.Name = "label1";
            label1.Size = new Size(239, 19);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(55, 138);
            label2.Name = "label2";
            label2.Size = new Size(85, 19);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(55, 172);
            label3.Name = "label3";
            label3.Size = new Size(83, 19);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(79, 208);
            label4.Name = "label4";
            label4.Size = new Size(59, 19);
            label4.TabIndex = 3;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.Location = new Point(76, 243);
            label5.Name = "label5";
            label5.Size = new Size(62, 19);
            label5.TabIndex = 4;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.Location = new Point(98, 280);
            label6.Name = "label6";
            label6.Size = new Size(40, 19);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 10F);
            txtFirstName.Location = new Point(146, 138);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(262, 25);
            txtFirstName.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 10F);
            txtLastName.Location = new Point(146, 172);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(262, 25);
            txtLastName.TabIndex = 7;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 10F);
            txtAge.Location = new Point(146, 279);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(262, 25);
            txtAge.TabIndex = 10;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.images;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(146, 310);
            button1.Name = "button1";
            button1.Size = new Size(262, 50);
            button1.TabIndex = 11;
            button1.Text = "SAVE RECORD";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cbCourse
            // 
            cbCourse.Font = new Font("Segoe UI", 10F);
            cbCourse.FormattingEnabled = true;
            cbCourse.Items.AddRange(new object[] { "ACT", "HM ", "BSOA" });
            cbCourse.Location = new Point(144, 205);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(264, 25);
            cbCourse.TabIndex = 12;
            // 
            // cbSection
            // 
            cbSection.Font = new Font("Segoe UI", 10F);
            cbSection.FormattingEnabled = true;
            cbSection.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cbSection.Location = new Point(146, 243);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(262, 25);
            cbSection.TabIndex = 13;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__2_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(536, 418);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(button1);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
        private Button button1;
        private ComboBox cbCourse;
        private ComboBox cbSection;
    }
}