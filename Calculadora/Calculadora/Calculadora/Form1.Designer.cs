namespace Calculadora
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
            Visor = new TextBox();
            Clearbtn = new Button();
            Divbtn = new Button();
            Multbtn = new Button();
            Subbtn = new Button();
            Addbtn = new Button();
            Resultbtn = new Button();
            Num7 = new Button();
            Num8 = new Button();
            Num9 = new Button();
            Num6 = new Button();
            Num5 = new Button();
            Num4 = new Button();
            Num1 = new Button();
            Num2 = new Button();
            Num3 = new Button();
            Virgulabtn = new Button();
            Num0 = new Button();
            SuspendLayout();
            // 
            // Visor
            // 
            Visor.Font = new Font("Arial", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Visor.Location = new Point(12, 27);
            Visor.Name = "Visor";
            Visor.Size = new Size(246, 44);
            Visor.TabIndex = 0;
            Visor.KeyPress += DigitarNumeros;
            // 
            // Clearbtn
            // 
            Clearbtn.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Clearbtn.Location = new Point(12, 77);
            Clearbtn.Name = "Clearbtn";
            Clearbtn.Size = new Size(189, 49);
            Clearbtn.TabIndex = 1;
            Clearbtn.Text = "C";
            Clearbtn.UseVisualStyleBackColor = true;
            Clearbtn.Click += Apagar;
            // 
            // Divbtn
            // 
            Divbtn.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Divbtn.Location = new Point(207, 77);
            Divbtn.Name = "Divbtn";
            Divbtn.Size = new Size(51, 49);
            Divbtn.TabIndex = 2;
            Divbtn.Text = "/";
            Divbtn.UseVisualStyleBackColor = true;
            Divbtn.Click += Divbtn_Click;
            // 
            // Multbtn
            // 
            Multbtn.Location = new Point(207, 132);
            Multbtn.Name = "Multbtn";
            Multbtn.Size = new Size(51, 49);
            Multbtn.TabIndex = 3;
            Multbtn.Text = "X";
            Multbtn.UseVisualStyleBackColor = true;
            Multbtn.Click += Multbtn_Click;
            // 
            // Subbtn
            // 
            Subbtn.Location = new Point(207, 187);
            Subbtn.Name = "Subbtn";
            Subbtn.Size = new Size(51, 49);
            Subbtn.TabIndex = 4;
            Subbtn.Text = "-";
            Subbtn.UseVisualStyleBackColor = true;
            Subbtn.Click += Subbtn_Click;
            // 
            // Addbtn
            // 
            Addbtn.Location = new Point(207, 242);
            Addbtn.Name = "Addbtn";
            Addbtn.Size = new Size(51, 49);
            Addbtn.TabIndex = 5;
            Addbtn.Text = "+";
            Addbtn.UseVisualStyleBackColor = true;
            Addbtn.Click += Addbtn_Click;
            // 
            // Resultbtn
            // 
            Resultbtn.Location = new Point(207, 297);
            Resultbtn.Name = "Resultbtn";
            Resultbtn.Size = new Size(51, 49);
            Resultbtn.TabIndex = 6;
            Resultbtn.Text = "=";
            Resultbtn.UseVisualStyleBackColor = true;
            Resultbtn.Click += Resultbtn_Click;
            // 
            // Num7
            // 
            Num7.Location = new Point(12, 132);
            Num7.Name = "Num7";
            Num7.Size = new Size(51, 49);
            Num7.TabIndex = 7;
            Num7.Text = "7";
            Num7.UseVisualStyleBackColor = true;
            Num7.Click += EscreverNumero;
            // 
            // Num8
            // 
            Num8.Location = new Point(81, 132);
            Num8.Name = "Num8";
            Num8.Size = new Size(51, 49);
            Num8.TabIndex = 8;
            Num8.Text = "8";
            Num8.UseVisualStyleBackColor = true;
            Num8.Click += EscreverNumero;
            // 
            // Num9
            // 
            Num9.Location = new Point(150, 132);
            Num9.Name = "Num9";
            Num9.Size = new Size(51, 49);
            Num9.TabIndex = 9;
            Num9.Text = "9";
            Num9.UseVisualStyleBackColor = true;
            Num9.Click += EscreverNumero;
            // 
            // Num6
            // 
            Num6.Location = new Point(150, 187);
            Num6.Name = "Num6";
            Num6.Size = new Size(51, 49);
            Num6.TabIndex = 12;
            Num6.Text = "6";
            Num6.UseVisualStyleBackColor = true;
            Num6.Click += EscreverNumero;
            // 
            // Num5
            // 
            Num5.Location = new Point(81, 187);
            Num5.Name = "Num5";
            Num5.Size = new Size(51, 49);
            Num5.TabIndex = 11;
            Num5.Text = "5";
            Num5.UseVisualStyleBackColor = true;
            Num5.Click += EscreverNumero;
            // 
            // Num4
            // 
            Num4.Location = new Point(12, 187);
            Num4.Name = "Num4";
            Num4.Size = new Size(51, 49);
            Num4.TabIndex = 10;
            Num4.Text = "4";
            Num4.UseVisualStyleBackColor = true;
            Num4.Click += EscreverNumero;
            // 
            // Num1
            // 
            Num1.Location = new Point(150, 242);
            Num1.Name = "Num1";
            Num1.Size = new Size(51, 49);
            Num1.TabIndex = 15;
            Num1.Text = "1";
            Num1.UseVisualStyleBackColor = true;
            Num1.Click += EscreverNumero;
            // 
            // Num2
            // 
            Num2.Location = new Point(81, 242);
            Num2.Name = "Num2";
            Num2.Size = new Size(51, 49);
            Num2.TabIndex = 14;
            Num2.Text = "2";
            Num2.UseVisualStyleBackColor = true;
            Num2.Click += EscreverNumero;
            // 
            // Num3
            // 
            Num3.Location = new Point(12, 242);
            Num3.Name = "Num3";
            Num3.Size = new Size(51, 49);
            Num3.TabIndex = 13;
            Num3.Text = "3";
            Num3.UseVisualStyleBackColor = true;
            Num3.Click += EscreverNumero;
            // 
            // Virgulabtn
            // 
            Virgulabtn.Location = new Point(150, 297);
            Virgulabtn.Name = "Virgulabtn";
            Virgulabtn.Size = new Size(51, 49);
            Virgulabtn.TabIndex = 18;
            Virgulabtn.Text = ",";
            Virgulabtn.UseVisualStyleBackColor = true;
            Virgulabtn.Click += Virgulabtn_Click;
            // 
            // Num0
            // 
            Num0.Location = new Point(12, 297);
            Num0.Name = "Num0";
            Num0.Size = new Size(120, 49);
            Num0.TabIndex = 17;
            Num0.Text = "0";
            Num0.UseVisualStyleBackColor = true;
            Num0.Click += EscreverNumero;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(270, 358);
            Controls.Add(Virgulabtn);
            Controls.Add(Num0);
            Controls.Add(Num1);
            Controls.Add(Num2);
            Controls.Add(Num3);
            Controls.Add(Num6);
            Controls.Add(Num5);
            Controls.Add(Num4);
            Controls.Add(Num9);
            Controls.Add(Num8);
            Controls.Add(Num7);
            Controls.Add(Resultbtn);
            Controls.Add(Addbtn);
            Controls.Add(Subbtn);
            Controls.Add(Multbtn);
            Controls.Add(Divbtn);
            Controls.Add(Clearbtn);
            Controls.Add(Visor);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Visor;
        private Button Clearbtn;
        private Button Divbtn;
        private Button Multbtn;
        private Button Subbtn;
        private Button Addbtn;
        private Button Resultbtn;
        private Button Num7;
        private Button Num8;
        private Button Num9;
        private Button Num6;
        private Button Num5;
        private Button Num4;
        private Button Num1;
        private Button Num2;
        private Button Num3;
        private Button Virgulabtn;
        private Button Num0;
    }
}
