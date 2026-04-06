namespace Parking_Ticket_Simulator
{
    partial class DisplayForm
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
            groupBox1 = new GroupBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            labelLicense = new Label();
            labelColor = new Label();
            labelModel = new Label();
            labelMake = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            label9 = new Label();
            labelBadge = new Label();
            label4 = new Label();
            labelName = new Label();
            groupBox3 = new GroupBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            labelFine = new Label();
            labelMinsParkd = new Label();
            labelMinsPurch = new Label();
            buttonExit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(72, 21);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 0;
            label1.Text = "Parking Ticket";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(labelLicense);
            groupBox1.Controls.Add(labelColor);
            groupBox1.Controls.Add(labelModel);
            groupBox1.Controls.Add(labelMake);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 63);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(252, 168);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Issued For This Car";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 133);
            label8.Name = "label8";
            label8.Size = new Size(49, 15);
            label8.TabIndex = 9;
            label8.Text = "License:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(30, 97);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 8;
            label7.Text = "Color:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 61);
            label6.Name = "label6";
            label6.Size = new Size(44, 15);
            label6.TabIndex = 7;
            label6.Text = "Model:";
            // 
            // labelLicense
            // 
            labelLicense.BorderStyle = BorderStyle.FixedSingle;
            labelLicense.Location = new Point(74, 127);
            labelLicense.Name = "labelLicense";
            labelLicense.Size = new Size(172, 27);
            labelLicense.TabIndex = 6;
            labelLicense.Text = "HOPEFULLY";
            labelLicense.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelColor
            // 
            labelColor.BorderStyle = BorderStyle.FixedSingle;
            labelColor.Location = new Point(74, 91);
            labelColor.Name = "labelColor";
            labelColor.Size = new Size(172, 27);
            labelColor.TabIndex = 4;
            labelColor.Text = "WILL";
            labelColor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelModel
            // 
            labelModel.BorderStyle = BorderStyle.FixedSingle;
            labelModel.Location = new Point(74, 55);
            labelModel.Name = "labelModel";
            labelModel.Size = new Size(172, 27);
            labelModel.TabIndex = 2;
            labelModel.Text = "USER";
            labelModel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelMake
            // 
            labelMake.BorderStyle = BorderStyle.FixedSingle;
            labelMake.Location = new Point(74, 19);
            labelMake.Name = "labelMake";
            labelMake.Size = new Size(172, 27);
            labelMake.TabIndex = 1;
            labelMake.Text = "THE";
            labelMake.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 25);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Make:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(labelBadge);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(labelName);
            groupBox2.Location = new Point(12, 237);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(252, 100);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Issuing Officer";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(30, 61);
            label9.Name = "label9";
            label9.Size = new Size(90, 15);
            label9.TabIndex = 12;
            label9.Text = "Badge Number:";
            // 
            // labelBadge
            // 
            labelBadge.BorderStyle = BorderStyle.FixedSingle;
            labelBadge.Location = new Point(126, 55);
            labelBadge.Name = "labelBadge";
            labelBadge.Size = new Size(120, 27);
            labelBadge.TabIndex = 11;
            labelBadge.Text = "EVER";
            labelBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(78, 25);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 10;
            label4.Text = "Name:";
            // 
            // labelName
            // 
            labelName.BorderStyle = BorderStyle.FixedSingle;
            labelName.Location = new Point(126, 19);
            labelName.Name = "labelName";
            labelName.Size = new Size(120, 27);
            labelName.TabIndex = 10;
            labelName.Text = "NEVER";
            labelName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(labelFine);
            groupBox3.Controls.Add(labelMinsParkd);
            groupBox3.Controls.Add(labelMinsPurch);
            groupBox3.Location = new Point(12, 343);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(252, 134);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Violation Info";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(104, 101);
            label13.Name = "label13";
            label13.Size = new Size(32, 15);
            label13.TabIndex = 17;
            label13.Text = "Fine:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(44, 63);
            label12.Name = "label12";
            label12.Size = new Size(92, 15);
            label12.TabIndex = 16;
            label12.Text = "Minutes Parked:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(25, 25);
            label11.Name = "label11";
            label11.Size = new Size(111, 15);
            label11.TabIndex = 13;
            label11.Text = "Minutes Purchased:";
            // 
            // labelFine
            // 
            labelFine.BorderStyle = BorderStyle.FixedSingle;
            labelFine.Location = new Point(142, 95);
            labelFine.Name = "labelFine";
            labelFine.Size = new Size(104, 27);
            labelFine.TabIndex = 15;
            labelFine.Text = "TEXT";
            labelFine.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelMinsParkd
            // 
            labelMinsParkd.BorderStyle = BorderStyle.FixedSingle;
            labelMinsParkd.Location = new Point(142, 57);
            labelMinsParkd.Name = "labelMinsParkd";
            labelMinsParkd.Size = new Size(104, 27);
            labelMinsParkd.TabIndex = 14;
            labelMinsParkd.Text = "THIS";
            labelMinsParkd.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelMinsPurch
            // 
            labelMinsPurch.BorderStyle = BorderStyle.FixedSingle;
            labelMinsPurch.Location = new Point(142, 19);
            labelMinsPurch.Name = "labelMinsPurch";
            labelMinsPurch.Size = new Size(104, 27);
            labelMinsPurch.TabIndex = 13;
            labelMinsPurch.Text = "SEE";
            labelMinsPurch.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(101, 492);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(75, 23);
            buttonExit.TabIndex = 4;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // DisplayForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(276, 529);
            Controls.Add(buttonExit);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "DisplayForm";
            Text = "Parking Ticket Display";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label5;
        private Label label2;
        private Label label8;
        private Label label7;
        private Label label6;
        private GroupBox groupBox2;
        private Label label9;
        private Label label4;
        private GroupBox groupBox3;
        private Label label13;
        private Label label12;
        private Label label11;
        private Button buttonExit;
        public Label labelModel;
        public Label labelMake;
        public Label labelColor;
        public Label labelLicense;
        public Label labelBadge;
        public Label labelName;
        public Label labelFine;
        public Label labelMinsParkd;
        public Label labelMinsPurch;
    }
}