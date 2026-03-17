namespace pacho_ang_data
{
    partial class StudentList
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
            txtSearch = new TextBox();
            btnsearch = new Button();
            dataGridView1 = new DataGridView();
            btnRefresh = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtId = new TextBox();
            txtFirst = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(21, 26);
            label1.Name = "label1";
            label1.Size = new Size(151, 19);
            label1.TabIndex = 0;
            label1.Text = "STDENT MASTER LIST";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(21, 92);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(320, 25);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // btnsearch
            // 
            btnsearch.BackColor = Color.Transparent;
            btnsearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnsearch.Location = new Point(347, 92);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(91, 29);
            btnsearch.TabIndex = 2;
            btnsearch.Text = "SEARCH";
            btnsearch.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(21, 136);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(620, 371);
            dataGridView1.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.Location = new Point(576, 37);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 28);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(738, 37);
            label2.Name = "label2";
            label2.Size = new Size(230, 19);
            label2.TabIndex = 5;
            label2.Text = "UPDATE STUDENT INFORMATION";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(719, 136);
            label3.Name = "label3";
            label3.Size = new Size(27, 19);
            label3.TabIndex = 6;
            label3.Text = "ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(663, 164);
            label4.Name = "label4";
            label4.Size = new Size(85, 19);
            label4.TabIndex = 7;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(663, 198);
            label5.Name = "label5";
            label5.Size = new Size(83, 19);
            label5.TabIndex = 8;
            label5.Text = "Last Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.Location = new Point(687, 231);
            label6.Name = "label6";
            label6.Size = new Size(59, 19);
            label6.TabIndex = 9;
            label6.Text = "Course:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.Location = new Point(687, 264);
            label7.Name = "label7";
            label7.Size = new Size(62, 19);
            label7.TabIndex = 10;
            label7.Text = "Section:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.Location = new Point(706, 295);
            label8.Name = "label8";
            label8.Size = new Size(40, 19);
            label8.TabIndex = 11;
            label8.Text = "Age:";
            // 
            // txtId
            // 
            txtId.Location = new Point(752, 136);
            txtId.Name = "txtId";
            txtId.Size = new Size(230, 23);
            txtId.TabIndex = 12;
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(752, 165);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(230, 23);
            txtFirst.TabIndex = 13;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Soothing_nature_backgrounds_2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1045, 534);
            Controls.Add(txtFirst);
            Controls.Add(txtId);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView1);
            Controls.Add(btnsearch);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSearch;
        private Button btnsearch;
        private DataGridView dataGridView1;
        private Button btnRefresh;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtId;
        private TextBox txtFirst;
    }
}