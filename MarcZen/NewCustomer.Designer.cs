namespace MarcZen
{
    partial class NewCustomer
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnExit = new RoundedButton();
            this.btnAddRental = new RoundedButton();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.tbName = new RoundedTextBoxContainer();
            this.roundedTextBoxContainer3 = new RoundedTextBoxContainer();
            this.roundedTextBoxContainer2 = new RoundedTextBoxContainer();
            this.roundedTextBoxContainer1 = new RoundedTextBoxContainer();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.tbEmail = new RoundedTextBoxContainer();
            this.label5 = new System.Windows.Forms.Label();
            this.cbVehicle = new RoundedComboBoxContainer();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.cbVehicle);
            this.panel1.Controls.Add(this.tbEmail);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtpEndDate);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnAddRental);
            this.panel1.Controls.Add(this.dtpStartDate);
            this.panel1.Controls.Add(this.tbName);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(222, 564);
            this.panel1.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(6, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Start Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(9, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Vehicle";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(9, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Name";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Black;
            this.btnExit.CornerRadius = 20;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(9, 400);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(200, 44);
            this.btnExit.Style = RoundedButton.ButtonStyles.ButtonX;
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAddRental
            // 
            this.btnAddRental.BackColor = System.Drawing.Color.Black;
            this.btnAddRental.CornerRadius = 20;
            this.btnAddRental.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRental.FlatAppearance.BorderSize = 0;
            this.btnAddRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRental.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAddRental.ForeColor = System.Drawing.Color.White;
            this.btnAddRental.Location = new System.Drawing.Point(9, 350);
            this.btnAddRental.Name = "btnAddRental";
            this.btnAddRental.Size = new System.Drawing.Size(200, 44);
            this.btnAddRental.Style = RoundedButton.ButtonStyles.ButtonX;
            this.btnAddRental.TabIndex = 5;
            this.btnAddRental.Text = "AddCustomer";
            this.btnAddRental.UseVisualStyleBackColor = false;
            this.btnAddRental.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(9, 245);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 20);
            this.dtpStartDate.TabIndex = 4;
            // 
            // tbName
            // 
            this.tbName.BackColor = System.Drawing.Color.Transparent;
            this.tbName.BackColorCustom = System.Drawing.Color.White;
            this.tbName.BorderColor = System.Drawing.Color.Black;
            this.tbName.BorderRadius = 10;
            this.tbName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbName.Location = new System.Drawing.Point(9, 38);
            this.tbName.Name = "tbName";
            this.tbName.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tbName.Size = new System.Drawing.Size(200, 35);
            this.tbName.TabIndex = 1;
            this.tbName.TextValue = "";
            this.tbName.Paint += new System.Windows.Forms.PaintEventHandler(this.tbName_Paint_1);
            // 
            // roundedTextBoxContainer3
            // 
            this.roundedTextBoxContainer3.BackColor = System.Drawing.Color.Transparent;
            this.roundedTextBoxContainer3.BackColorCustom = System.Drawing.Color.White;
            this.roundedTextBoxContainer3.BorderColor = System.Drawing.Color.Black;
            this.roundedTextBoxContainer3.BorderRadius = 10;
            this.roundedTextBoxContainer3.Location = new System.Drawing.Point(10, 312);
            this.roundedTextBoxContainer3.Name = "roundedTextBoxContainer3";
            this.roundedTextBoxContainer3.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.roundedTextBoxContainer3.Size = new System.Drawing.Size(200, 36);
            this.roundedTextBoxContainer3.TabIndex = 9;
            this.roundedTextBoxContainer3.TextValue = "";
            // 
            // roundedTextBoxContainer2
            // 
            this.roundedTextBoxContainer2.BackColor = System.Drawing.Color.Transparent;
            this.roundedTextBoxContainer2.BackColorCustom = System.Drawing.Color.White;
            this.roundedTextBoxContainer2.BorderColor = System.Drawing.Color.Black;
            this.roundedTextBoxContainer2.BorderRadius = 10;
            this.roundedTextBoxContainer2.Location = new System.Drawing.Point(10, 137);
            this.roundedTextBoxContainer2.Name = "roundedTextBoxContainer2";
            this.roundedTextBoxContainer2.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.roundedTextBoxContainer2.Size = new System.Drawing.Size(314, 36);
            this.roundedTextBoxContainer2.TabIndex = 8;
            this.roundedTextBoxContainer2.TextValue = "";
            // 
            // roundedTextBoxContainer1
            // 
            this.roundedTextBoxContainer1.BackColor = System.Drawing.Color.Transparent;
            this.roundedTextBoxContainer1.BackColorCustom = System.Drawing.Color.White;
            this.roundedTextBoxContainer1.BorderColor = System.Drawing.Color.Black;
            this.roundedTextBoxContainer1.BorderRadius = 10;
            this.roundedTextBoxContainer1.Location = new System.Drawing.Point(10, 47);
            this.roundedTextBoxContainer1.Name = "roundedTextBoxContainer1";
            this.roundedTextBoxContainer1.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.roundedTextBoxContainer1.Size = new System.Drawing.Size(314, 35);
            this.roundedTextBoxContainer1.TabIndex = 7;
            this.roundedTextBoxContainer1.TextValue = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(4, 285);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "End Date";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(7, 304);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 20);
            this.dtpEndDate.TabIndex = 12;
            // 
            // tbEmail
            // 
            this.tbEmail.BackColor = System.Drawing.Color.Transparent;
            this.tbEmail.BackColorCustom = System.Drawing.Color.White;
            this.tbEmail.BorderColor = System.Drawing.Color.Black;
            this.tbEmail.BorderRadius = 10;
            this.tbEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbEmail.Location = new System.Drawing.Point(9, 178);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tbEmail.Size = new System.Drawing.Size(200, 35);
            this.tbEmail.TabIndex = 9;
            this.tbEmail.TextValue = "";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(9, 159);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Email";
            // 
            // cbVehicle
            // 
            this.cbVehicle.BackColor = System.Drawing.Color.Transparent;
            this.cbVehicle.BackColorCustom = System.Drawing.Color.White;
            this.cbVehicle.BorderColor = System.Drawing.Color.Black;
            this.cbVehicle.BorderRadius = 10;
            this.cbVehicle.Location = new System.Drawing.Point(9, 109);
            this.cbVehicle.Name = "cbVehicle";
            this.cbVehicle.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.cbVehicle.SelectedTextValue = "";
            this.cbVehicle.Size = new System.Drawing.Size(200, 35);
            this.cbVehicle.TabIndex = 10;
            // 
            // NewCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 464);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.roundedTextBoxContainer3);
            this.Controls.Add(this.roundedTextBoxContainer2);
            this.Controls.Add(this.roundedTextBoxContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NewCustomer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NewCustomer";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private RoundedButton btnExit;
        private RoundedButton btnAddRental;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private RoundedTextBoxContainer tbName;
        private RoundedTextBoxContainer roundedTextBoxContainer3;
        private RoundedTextBoxContainer roundedTextBoxContainer2;
        private RoundedTextBoxContainer roundedTextBoxContainer1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private RoundedTextBoxContainer tbEmail;
        private System.Windows.Forms.Label label5;
        private RoundedComboBoxContainer cbVehicle;
    }
}