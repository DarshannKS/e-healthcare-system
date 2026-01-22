namespace EHealthCare
{
    partial class PatientHome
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
            this.btnViewTest = new System.Windows.Forms.Button();
            this.btnViewTreatment = new System.Windows.Forms.Button();
            this.ExitButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btnViewTest
            // 
            this.btnViewTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewTest.Location = new System.Drawing.Point(207, 3);
            this.btnViewTest.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewTest.Name = "btnViewTest";
            this.btnViewTest.Size = new System.Drawing.Size(96, 66);
            this.btnViewTest.TabIndex = 41;
            this.btnViewTest.Text = "View Medical Test Patient";
            this.btnViewTest.UseVisualStyleBackColor = true;
            this.btnViewTest.Click += new System.EventHandler(this.btnViewTest_Click);
            // 
            // btnViewTreatment
            // 
            this.btnViewTreatment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewTreatment.Location = new System.Drawing.Point(11, 3);
            this.btnViewTreatment.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewTreatment.Name = "btnViewTreatment";
            this.btnViewTreatment.Size = new System.Drawing.Size(96, 66);
            this.btnViewTreatment.TabIndex = 39;
            this.btnViewTreatment.Text = "View Treatment";
            this.btnViewTreatment.UseVisualStyleBackColor = true;
            this.btnViewTreatment.Click += new System.EventHandler(this.btnViewTreatment_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.Location = new System.Drawing.Point(604, 3);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(96, 66);
            this.ExitButton.TabIndex = 37;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::EHealthCare.Properties.Resources.Medical;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Location = new System.Drawing.Point(4, 74);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(696, 414);
            this.panel1.TabIndex = 38;
            // 
            // PatientHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 491);
            this.Controls.Add(this.btnViewTest);
            this.Controls.Add(this.btnViewTreatment);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ExitButton);
            this.Name = "PatientHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PatientHome";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnViewTest;
        private System.Windows.Forms.Button btnViewTreatment;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button ExitButton;
    }
}