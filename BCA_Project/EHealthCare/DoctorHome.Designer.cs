namespace EHealthCare
{
    partial class DoctorHome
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
            this.ExitButton = new System.Windows.Forms.Button();
            this.btnAddMedicinePrescription = new System.Windows.Forms.Button();
            this.btnMedicalTestPatient = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnViewTest = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ExitButton
            // 
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.Location = new System.Drawing.Point(601, 1);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(96, 66);
            this.ExitButton.TabIndex = 32;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // btnAddMedicinePrescription
            // 
            this.btnAddMedicinePrescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMedicinePrescription.Location = new System.Drawing.Point(4, 1);
            this.btnAddMedicinePrescription.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddMedicinePrescription.Name = "btnAddMedicinePrescription";
            this.btnAddMedicinePrescription.Size = new System.Drawing.Size(96, 66);
            this.btnAddMedicinePrescription.TabIndex = 34;
            this.btnAddMedicinePrescription.Text = "Medicine Prescription";
            this.btnAddMedicinePrescription.UseVisualStyleBackColor = true;
            this.btnAddMedicinePrescription.Click += new System.EventHandler(this.btnAddMedicinePrescription_Click);
            // 
            // btnMedicalTestPatient
            // 
            this.btnMedicalTestPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMedicalTestPatient.Location = new System.Drawing.Point(104, 1);
            this.btnMedicalTestPatient.Margin = new System.Windows.Forms.Padding(2);
            this.btnMedicalTestPatient.Name = "btnMedicalTestPatient";
            this.btnMedicalTestPatient.Size = new System.Drawing.Size(96, 66);
            this.btnMedicalTestPatient.TabIndex = 35;
            this.btnMedicalTestPatient.Text = "Add Medical Test Patient";
            this.btnMedicalTestPatient.UseVisualStyleBackColor = true;
            this.btnMedicalTestPatient.Click += new System.EventHandler(this.btnMedicalTestPatient_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::EHealthCare.Properties.Resources.Medical;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Location = new System.Drawing.Point(1, 72);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(696, 414);
            this.panel1.TabIndex = 33;
            // 
            // btnViewTest
            // 
            this.btnViewTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewTest.Location = new System.Drawing.Point(204, 1);
            this.btnViewTest.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewTest.Name = "btnViewTest";
            this.btnViewTest.Size = new System.Drawing.Size(96, 66);
            this.btnViewTest.TabIndex = 36;
            this.btnViewTest.Text = "View Medical Test Patient";
            this.btnViewTest.UseVisualStyleBackColor = true;
            this.btnViewTest.Click += new System.EventHandler(this.btnViewTest_Click);
            // 
            // DoctorHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 491);
            this.Controls.Add(this.btnViewTest);
            this.Controls.Add(this.btnMedicalTestPatient);
            this.Controls.Add(this.btnAddMedicinePrescription);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ExitButton);
            this.Name = "DoctorHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doctor Home";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Button btnAddMedicinePrescription;
        private System.Windows.Forms.Button btnMedicalTestPatient;
        private System.Windows.Forms.Button btnViewTest;
    }
}