Kumo Akira
namespace Simple_claculator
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            plus = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button1 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            CE = new Button();
            button16 = new Button();
            SuspendLayout();
            //
            // contextMenuStrip1
            //
            contextMenuStrip1.ImageScalingSize = new Size(32, 32);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            //
            // textBox1
            //
            textBox1.Location = new Point(298, 71);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(626, 39);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged_1;
            textBox1.KeyPress += textBox1_KeyPress;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(133, 74);
            label1.Name = "label1";
            label1.Size = new Size(159, 32);
            label1.TabIndex = 2;
            label1.Text = "Number .No1";
            label1.Click += label1_Click;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(133, 171);
            label2.Name = "label2";
            label2.Size = new Size(159, 32);
            label2.TabIndex = 4;
            label2.Text = "Number .No2";
            label2.Click += label2_Click;
            //
            // textBox2
            //
            textBox2.Location = new Point(298, 168);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(626, 39);
            textBox2.TabIndex = 3;
            textBox2.KeyPress += textBox2_KeyPress;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new Point(133, 356);
            label3.Name = "label3";
            label3.Size = new Size(78, 32);
            label3.TabIndex = 6;
            label3.Text = "Result";
            //
            // textBox3
            //
            textBox3.Location = new Point(298, 353);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(626, 39);
            textBox3.TabIndex = 5;
            //
            // plus
            //
            plus.BackColor = Color.DarkGray;
            plus.Location = new Point(298, 229);
            plus.Name = "plus";
            plus.Size = new Size(84, 51);
            plus.TabIndex = 7;
            plus.Text = "+";
            plus.UseVisualStyleBackColor = false;
            plus.Click += button1_Click;
            //
            // button2
            //
            button2.BackColor = Color.DarkGray;
            button2.Location = new Point(452, 229);
            button2.Name = "button2";
            button2.Size = new Size(105, 51);
            button2.TabIndex = 8;
            button2.Text = "-";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            //
            // button3
            //
            button3.BackColor = Color.DarkGray;
            button3.Location = new Point(626, 229);
            button3.Name = "button3";
            button3.Size = new Size(87, 51);
            button3.TabIndex = 9;
            button3.Text = "*";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            //
            // button4
            //
            button4.BackColor = Color.DarkGray;
            button4.Location = new Point(802, 229);
            button4.Name = "button4";
            button4.Size = new Size(99, 51);
            button4.TabIndex = 10;
            button4.Text = "/";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            //
            // button5
            //
            button5.BackColor = Color.CornflowerBlue;
            button5.Location = new Point(1819, 379);
            button5.Name = "button5";
            button5.Size = new Size(150, 46);
            button5.TabIndex = 11;
            button5.Text = "Close";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            //
            // button1
            //
            button1.Location = new Point(1200, 74);
            button1.Name = "button1";
            button1.Size = new Size(104, 53);
            button1.TabIndex = 12;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            //
            // button6
            //
            button6.Location = new Point(1200, 314);
            button6.Name = "button6";
            button6.Size = new Size(104, 53);
            button6.TabIndex = 13;
            button6.Text = ".";
            button6.UseVisualStyleBackColor = true;
            //
            // button7
            //
            button7.Location = new Point(1509, 229);
            button7.Name = "button7";
            button7.Size = new Size(104, 53);
            button7.TabIndex = 14;
            button7.Text = "9";
            button7.UseVisualStyleBackColor = true;
            //
            // button8
            //
            button8.Location = new Point(1509, 154);
            button8.Name = "button8";
            button8.Size = new Size(104, 53);
            button8.TabIndex = 15;
            button8.Text = "6";
            button8.UseVisualStyleBackColor = true;
            //
            // button9
            //
            button9.Location = new Point(1509, 74);
            button9.Name = "button9";
            button9.Size = new Size(104, 53);
            button9.TabIndex = 16;
            button9.Text = "3";
            button9.UseVisualStyleBackColor = true;
            //
            // button10
            //
            button10.Location = new Point(1350, 74);
            button10.Name = "button10";
            button10.Size = new Size(104, 53);
            button10.TabIndex = 17;
            button10.Text = "2";
            button10.UseVisualStyleBackColor = true;
            //
            // button11
            //
            button11.Location = new Point(1350, 150);
            button11.Name = "button11";
            button11.Size = new Size(104, 53);
            button11.TabIndex = 18;
            button11.Text = "5";
            button11.UseVisualStyleBackColor = true;
            //
            // button12
            //
            button12.Location = new Point(1350, 229);
            button12.Name = "button12";
            button12.Size = new Size(104, 53);
            button12.TabIndex = 19;
            button12.Text = "8";
            button12.UseVisualStyleBackColor = true;
            //
            // button13
            //
            button13.Location = new Point(1200, 229);
            button13.Name = "button13";
            button13.Size = new Size(104, 53);
            button13.TabIndex = 20;
            button13.Text = "7";
            button13.UseVisualStyleBackColor = true;
            //
            // button14
            //
            button14.Location = new Point(1200, 154);
            button14.Name = "button14";
            button14.Size = new Size(104, 53);
            button14.TabIndex = 21;
            button14.Text = "4";
            button14.UseVisualStyleBackColor = true;
            //
            // CE
            //
            CE.Location = new Point(1509, 314);
            CE.Name = "CE";
            CE.Size = new Size(104, 53);
            CE.TabIndex = 22;
            CE.Text = "CE";
            CE.UseVisualStyleBackColor = true;
            CE.Click += button15_Click_1;
            //
            // button16
            //
            button16.Location = new Point(1350, 314);
            button16.Name = "button16";
            button16.Size = new Size(104, 53);
            button16.TabIndex = 23;
            button16.Text = "0";
            button16.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(2004, 447);
            Controls.Add(button16);
            Controls.Add(CE);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(plus);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Button plus;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button CE;
        private Button button16;
        protected internal Button button1;
    }
}
