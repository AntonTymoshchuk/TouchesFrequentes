namespace TouchesFréquentes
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

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000;
                return cp;
            }
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            a1Button = new Button();
            a2Button = new Button();
            cButton = new Button();
            oeButton = new Button();
            aeButton = new Button();
            e4Button = new Button();
            e3Button = new Button();
            e2Button = new Button();
            e1Button = new Button();
            i1Button = new Button();
            i2Button = new Button();
            oButton = new Button();
            u1Button = new Button();
            u2Button = new Button();
            u3Button = new Button();
            yButton = new Button();
            guillemets1Button = new Button();
            guillemets2Button = new Button();
            shiftButton = new Button();
            SuspendLayout();
            // 
            // a1Button
            // 
            a1Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            a1Button.Location = new Point(112, 12);
            a1Button.Name = "a1Button";
            a1Button.Size = new Size(44, 44);
            a1Button.TabIndex = 2;
            a1Button.Text = "â";
            a1Button.UseVisualStyleBackColor = true;
            a1Button.Click += Button_Click;
            // 
            // a2Button
            // 
            a2Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            a2Button.Location = new Point(62, 12);
            a2Button.Name = "a2Button";
            a2Button.Size = new Size(44, 44);
            a2Button.TabIndex = 1;
            a2Button.Text = "à";
            a2Button.UseVisualStyleBackColor = true;
            a2Button.Click += Button_Click;
            // 
            // cButton
            // 
            cButton.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cButton.Location = new Point(12, 62);
            cButton.Name = "cButton";
            cButton.Size = new Size(44, 44);
            cButton.TabIndex = 3;
            cButton.Text = "ç";
            cButton.UseVisualStyleBackColor = true;
            cButton.Click += Button_Click;
            // 
            // oeButton
            // 
            oeButton.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            oeButton.Location = new Point(62, 362);
            oeButton.Name = "oeButton";
            oeButton.Size = new Size(44, 44);
            oeButton.TabIndex = 16;
            oeButton.Text = "œ";
            oeButton.UseVisualStyleBackColor = true;
            oeButton.Click += Button_Click;
            // 
            // aeButton
            // 
            aeButton.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            aeButton.Location = new Point(12, 362);
            aeButton.Name = "aeButton";
            aeButton.Size = new Size(44, 44);
            aeButton.TabIndex = 15;
            aeButton.Text = "æ";
            aeButton.UseVisualStyleBackColor = true;
            aeButton.Click += Button_Click;
            // 
            // e4Button
            // 
            e4Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            e4Button.Location = new Point(212, 112);
            e4Button.Name = "e4Button";
            e4Button.Size = new Size(44, 44);
            e4Button.TabIndex = 7;
            e4Button.Text = "ë";
            e4Button.UseVisualStyleBackColor = true;
            e4Button.Click += Button_Click;
            // 
            // e3Button
            // 
            e3Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            e3Button.Location = new Point(62, 112);
            e3Button.Name = "e3Button";
            e3Button.Size = new Size(44, 44);
            e3Button.TabIndex = 4;
            e3Button.Text = "è";
            e3Button.UseVisualStyleBackColor = true;
            e3Button.Click += Button_Click;
            // 
            // e2Button
            // 
            e2Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            e2Button.Location = new Point(112, 112);
            e2Button.Name = "e2Button";
            e2Button.Size = new Size(44, 44);
            e2Button.TabIndex = 5;
            e2Button.Text = "ê";
            e2Button.UseVisualStyleBackColor = true;
            e2Button.Click += Button_Click;
            // 
            // e1Button
            // 
            e1Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            e1Button.Location = new Point(162, 112);
            e1Button.Name = "e1Button";
            e1Button.Size = new Size(44, 44);
            e1Button.TabIndex = 6;
            e1Button.Text = "é";
            e1Button.UseVisualStyleBackColor = true;
            e1Button.Click += Button_Click;
            // 
            // i1Button
            // 
            i1Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            i1Button.Location = new Point(112, 162);
            i1Button.Name = "i1Button";
            i1Button.Size = new Size(44, 44);
            i1Button.TabIndex = 8;
            i1Button.Text = "î";
            i1Button.UseVisualStyleBackColor = true;
            i1Button.Click += Button_Click;
            // 
            // i2Button
            // 
            i2Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            i2Button.Location = new Point(212, 162);
            i2Button.Name = "i2Button";
            i2Button.Size = new Size(44, 44);
            i2Button.TabIndex = 9;
            i2Button.Text = "ï";
            i2Button.UseVisualStyleBackColor = true;
            i2Button.Click += Button_Click;
            // 
            // oButton
            // 
            oButton.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            oButton.Location = new Point(112, 212);
            oButton.Name = "oButton";
            oButton.Size = new Size(44, 44);
            oButton.TabIndex = 10;
            oButton.Text = "ô";
            oButton.UseVisualStyleBackColor = true;
            oButton.Click += Button_Click;
            // 
            // u1Button
            // 
            u1Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            u1Button.Location = new Point(112, 262);
            u1Button.Name = "u1Button";
            u1Button.Size = new Size(44, 44);
            u1Button.TabIndex = 12;
            u1Button.Text = "û";
            u1Button.UseVisualStyleBackColor = true;
            u1Button.Click += Button_Click;
            // 
            // u2Button
            // 
            u2Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            u2Button.Location = new Point(62, 262);
            u2Button.Name = "u2Button";
            u2Button.Size = new Size(44, 44);
            u2Button.TabIndex = 11;
            u2Button.Text = "ù";
            u2Button.UseVisualStyleBackColor = true;
            u2Button.Click += Button_Click;
            // 
            // u3Button
            // 
            u3Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            u3Button.Location = new Point(212, 262);
            u3Button.Name = "u3Button";
            u3Button.Size = new Size(44, 44);
            u3Button.TabIndex = 13;
            u3Button.Text = "ü";
            u3Button.UseVisualStyleBackColor = true;
            u3Button.Click += Button_Click;
            // 
            // yButton
            // 
            yButton.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            yButton.Location = new Point(212, 312);
            yButton.Name = "yButton";
            yButton.Size = new Size(44, 44);
            yButton.TabIndex = 14;
            yButton.Text = "ÿ";
            yButton.UseVisualStyleBackColor = true;
            yButton.Click += Button_Click;
            // 
            // guillemets1Button
            // 
            guillemets1Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guillemets1Button.Location = new Point(112, 362);
            guillemets1Button.Name = "guillemets1Button";
            guillemets1Button.Size = new Size(44, 44);
            guillemets1Button.TabIndex = 17;
            guillemets1Button.Text = "« ";
            guillemets1Button.UseVisualStyleBackColor = true;
            guillemets1Button.Click += Button_Click;
            // 
            // guillemets2Button
            // 
            guillemets2Button.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guillemets2Button.Location = new Point(162, 362);
            guillemets2Button.Name = "guillemets2Button";
            guillemets2Button.Size = new Size(44, 44);
            guillemets2Button.TabIndex = 18;
            guillemets2Button.Text = " »";
            guillemets2Button.UseVisualStyleBackColor = true;
            guillemets2Button.Click += Button_Click;
            // 
            // shiftButton
            // 
            shiftButton.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shiftButton.Location = new Point(12, 412);
            shiftButton.Name = "shiftButton";
            shiftButton.Size = new Size(94, 44);
            shiftButton.TabIndex = 19;
            shiftButton.Text = "Shift";
            shiftButton.UseVisualStyleBackColor = true;
            shiftButton.Click += ShiftButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(268, 468);
            Controls.Add(shiftButton);
            Controls.Add(guillemets2Button);
            Controls.Add(guillemets1Button);
            Controls.Add(yButton);
            Controls.Add(u3Button);
            Controls.Add(u2Button);
            Controls.Add(u1Button);
            Controls.Add(oButton);
            Controls.Add(i2Button);
            Controls.Add(i1Button);
            Controls.Add(e1Button);
            Controls.Add(e2Button);
            Controls.Add(e3Button);
            Controls.Add(e4Button);
            Controls.Add(aeButton);
            Controls.Add(oeButton);
            Controls.Add(cButton);
            Controls.Add(a2Button);
            Controls.Add(a1Button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "Touches";
            TopMost = true;
            ResumeLayout(false);
        }

        #endregion

        private Button a1Button;
        private Button a2Button;
        private Button cButton;
        private Button oeButton;
        private Button aeButton;
        private Button e4Button;
        private Button e3Button;
        private Button e2Button;
        private Button e1Button;
        private Button i1Button;
        private Button i2Button;
        private Button oButton;
        private Button u1Button;
        private Button u2Button;
        private Button u3Button;
        private Button yButton;
        private Button guillemets1Button;
        private Button guillemets2Button;
        private Button shiftButton;
    }
}
