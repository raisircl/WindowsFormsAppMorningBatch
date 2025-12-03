namespace WindowsFormsAppMorningBatch
{
    partial class FrmDataBinding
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
            this.cmbStates = new System.Windows.Forms.ComboBox();
            this.cmbDistricts = new System.Windows.Forms.ComboBox();
            this.cmbCities = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // cmbStates
            // 
            this.cmbStates.FormattingEnabled = true;
            this.cmbStates.Location = new System.Drawing.Point(67, 26);
            this.cmbStates.Name = "cmbStates";
            this.cmbStates.Size = new System.Drawing.Size(204, 24);
            this.cmbStates.TabIndex = 0;
            this.cmbStates.SelectedIndexChanged += new System.EventHandler(this.cmbStates_SelectedIndexChanged);
            // 
            // cmbDistricts
            // 
            this.cmbDistricts.FormattingEnabled = true;
            this.cmbDistricts.Location = new System.Drawing.Point(67, 88);
            this.cmbDistricts.Name = "cmbDistricts";
            this.cmbDistricts.Size = new System.Drawing.Size(204, 24);
            this.cmbDistricts.TabIndex = 1;
            this.cmbDistricts.SelectedIndexChanged += new System.EventHandler(this.cmbDistricts_SelectedIndexChanged);
            // 
            // cmbCities
            // 
            this.cmbCities.FormattingEnabled = true;
            this.cmbCities.Location = new System.Drawing.Point(67, 154);
            this.cmbCities.Name = "cmbCities";
            this.cmbCities.Size = new System.Drawing.Size(204, 24);
            this.cmbCities.TabIndex = 2;
            // 
            // FrmDataBinding
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbCities);
            this.Controls.Add(this.cmbDistricts);
            this.Controls.Add(this.cmbStates);
            this.Name = "FrmDataBinding";
            this.Text = "FrmDataBinding";
            this.Load += new System.EventHandler(this.FrmDataBinding_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbStates;
        private System.Windows.Forms.ComboBox cmbDistricts;
        private System.Windows.Forms.ComboBox cmbCities;
    }
}