namespace WinFormsApp1
{
    partial class my_sql3_comboBox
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
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(284, 289);
            label5.Name = "label5";
            label5.Size = new Size(37, 21);
            label5.TabIndex = 23;
            label5.Text = "City";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(284, 254);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 22;
            label4.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(284, 219);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 21;
            label3.Text = "Last Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(284, 184);
            label2.Name = "label2";
            label2.Size = new Size(86, 21);
            label2.TabIndex = 20;
            label2.Text = "First Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(284, 149);
            label1.Name = "label1";
            label1.Size = new Size(25, 21);
            label1.TabIndex = 19;
            label1.Text = "ID";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(381, 281);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(135, 29);
            textBox5.TabIndex = 18;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(381, 246);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(135, 29);
            textBox4.TabIndex = 17;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(381, 211);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(135, 29);
            textBox3.TabIndex = 16;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(381, 176);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(135, 29);
            textBox2.TabIndex = 15;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(381, 141);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(52, 29);
            textBox1.TabIndex = 14;
            // 
            // button1
            // 
            button1.Location = new Point(403, 364);
            button1.Name = "button1";
            button1.Size = new Size(102, 31);
            button1.TabIndex = 24;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // my_sql3_comboBox
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "my_sql3_comboBox";
            Text = "my_sql3_comboBox";
            Load += my_sql3_comboBox_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button button1;
    }
}