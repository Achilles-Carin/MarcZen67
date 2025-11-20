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
            this.tbEmail = new RoundedTextBoxContainer();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnExit = new RoundedButton();
            this.btnAddCustomer = new RoundedButton();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.tbName = new RoundedTextBoxContainer();
            this.roundedTextBoxContainer3 = new RoundedTextBoxContainer();
            this.roundedTextBoxContainer2 = new RoundedTextBoxContainer();
            this.roundedTextBoxContainer1 = new RoundedTextBoxContainer();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tbEmail);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnAddCustomer);
            this.panel1.Controls.Add(this.dtpStartDate);
            this.panel1.Controls.Add(this.tbName);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(222, 352);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // tbEmail
            // 
            this.tbEmail.BackColor = System.Drawing.Color.Transparent;
            this.tbEmail.BackColorCustom = System.Drawing.Color.White;
            this.tbEmail.BorderColor = System.Drawing.Color.Black;
            this.tbEmail.BorderRadius = 10;
            this.tbEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbEmail.Location = new System.Drawing.Point(11, 129);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tbEmail.Size = new System.Drawing.Size(200, 35);
            this.tbEmail.TabIndex = 2;
            this.tbEmail.TextValue = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(8, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Start Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(11, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Email";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(11, 30);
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
            this.btnExit.Location = new System.Drawing.Point(11, 292);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(200, 44);
            this.btnExit.Style = RoundedButton.ButtonStyles.ButtonX;
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.BackColor = System.Drawing.Color.Black;
            this.btnAddCustomer.CornerRadius = 20;
            this.btnAddCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCustomer.FlatAppearance.BorderSize = 0;
            this.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCustomer.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAddCustomer.ForeColor = System.Drawing.Color.White;
            this.btnAddCustomer.Location = new System.Drawing.Point(11, 242);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(200, 44);
            this.btnAddCustomer.Style = RoundedButton.ButtonStyles.ButtonX;
            this.btnAddCustomer.TabIndex = 5;
            this.btnAddCustomer.Text = "Add Customer";
            this.btnAddCustomer.UseVisualStyleBackColor = false;
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomerl_Click);
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(11, 206);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 20);
            this.dtpStartDate.TabIndex = 3;
            // 
            // tbName
            // 
            this.tbName.BackColor = System.Drawing.Color.Transparent;
            this.tbName.BackColorCustom = System.Drawing.Color.White;
            this.tbName.BorderColor = System.Drawing.Color.Black;
            this.tbName.BorderRadius = 10;
            this.tbName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbName.Location = new System.Drawing.Point(11, 49);
            this.tbName.Name = "tbName";
            this.tbName.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tbName.Size = new System.Drawing.Size(200, 35);
            this.tbName.TabIndex = 1;
            this.tbName.TextValue = "";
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
            this.roundedTextBoxContainer3.TabIndex = 5;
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
            this.roundedTextBoxContainer2.TabIndex = 3;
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
            this.roundedTextBoxContainer1.TabIndex = 2;
            this.roundedTextBoxContainer1.TextValue = "";
            // 
            // NewCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 352);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NewCustomer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NewRental";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private RoundedTextBoxContainer roundedTextBoxContainer1;
        private RoundedTextBoxContainer roundedTextBoxContainer2;
        private RoundedTextBoxContainer roundedTextBoxContainer3;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private RoundedTextBoxContainer tbName;
        private RoundedButton btnExit;
        private RoundedButton btnAddCustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private RoundedTextBoxContainer tbEmail;
    }
}