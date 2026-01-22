namespace EHealthCare
{
    partial class PatientViewMedicalTest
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
            this.label3 = new System.Windows.Forms.Label();
            this.lstPatient = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(50, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(313, 17);
            this.label3.TabIndex = 69;
            this.label3.Text = "Double Click on Test Id To View Patient Test File";
            // 
            // lstPatient
            // 
            this.lstPatient.FullRowSelect = true;
            this.lstPatient.GridLines = true;
            this.lstPatient.Location = new System.Drawing.Point(23, 41);
            this.lstPatient.Name = "lstPatient";
            this.lstPatient.Size = new System.Drawing.Size(382, 211);
            this.lstPatient.TabIndex = 68;
            this.lstPatient.UseCompatibleStateImageBehavior = false;
            this.lstPatient.View = System.Windows.Forms.View.Details;
            this.lstPatient.DoubleClick += new System.EventHandler(this.lstPatient_DoubleClick);
            // 
            // PatientViewMedicalTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 285);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lstPatient);
            this.Name = "PatientViewMedicalTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PatientViewMedicalTest";
            this.Load += new System.EventHandler(this.PatientViewMedicalTest_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView lstPatient;
    }
}