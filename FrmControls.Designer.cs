namespace WindowsFormsAppMorningBatch
{
    partial class FrmControls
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
            this.chkStudy = new System.Windows.Forms.CheckBox();
            this.ChkPlaying = new System.Windows.Forms.CheckBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.chkbList = new System.Windows.Forms.CheckedListBox();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.lblSelectedCourses = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNewCourse = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // chkStudy
            // 
            this.chkStudy.AutoSize = true;
            this.chkStudy.Location = new System.Drawing.Point(42, 60);
            this.chkStudy.Name = "chkStudy";
            this.chkStudy.Size = new System.Drawing.Size(63, 20);
            this.chkStudy.TabIndex = 0;
            this.chkStudy.Text = "Study";
            this.chkStudy.UseVisualStyleBackColor = true;
            // 
            // ChkPlaying
            // 
            this.ChkPlaying.AutoSize = true;
            this.ChkPlaying.Location = new System.Drawing.Point(42, 95);
            this.ChkPlaying.Name = "ChkPlaying";
            this.ChkPlaying.Size = new System.Drawing.Size(74, 20);
            this.ChkPlaying.TabIndex = 1;
            this.ChkPlaying.Text = "Playing";
            this.ChkPlaying.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(55, 153);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(132, 49);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "Submit";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // chkbList
            // 
            this.chkbList.CheckOnClick = true;
            this.chkbList.FormattingEnabled = true;
            this.chkbList.Items.AddRange(new object[] {
            "C",
            "C++",
            "JAVA",
            "C#",
            ".NET",
            "HTML"});
            this.chkbList.Location = new System.Drawing.Point(246, 60);
            this.chkbList.Name = "chkbList";
            this.chkbList.Size = new System.Drawing.Size(172, 157);
            this.chkbList.TabIndex = 3;
            // 
            // btnDisplay
            // 
            this.btnDisplay.Location = new System.Drawing.Point(424, 82);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(100, 45);
            this.btnDisplay.TabIndex = 4;
            this.btnDisplay.Text = "Display ";
            this.btnDisplay.UseVisualStyleBackColor = true;
            this.btnDisplay.Click += new System.EventHandler(this.btnDisplay_Click);
            // 
            // lblSelectedCourses
            // 
            this.lblSelectedCourses.AutoSize = true;
            this.lblSelectedCourses.Location = new System.Drawing.Point(552, 82);
            this.lblSelectedCourses.Name = "lblSelectedCourses";
            this.lblSelectedCourses.Size = new System.Drawing.Size(91, 16);
            this.lblSelectedCourses.TabIndex = 5;
            this.lblSelectedCourses.Text = "Your Courses:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(254, 245);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Course Name";
            // 
            // txtNewCourse
            // 
            this.txtNewCourse.Location = new System.Drawing.Point(257, 264);
            this.txtNewCourse.Name = "txtNewCourse";
            this.txtNewCourse.Size = new System.Drawing.Size(235, 22);
            this.txtNewCourse.TabIndex = 7;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(257, 292);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 52);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add Course";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(663, 33);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(210, 228);
            this.listBox1.TabIndex = 9;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(475, 180);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(106, 22);
            this.dateTimePicker1.TabIndex = 10;
            // 
            // comboBox1
            // 
            this.comboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "C",
            "C++",
            "JAVA",
            "Oracle",
            "MY SQL",
            "DBMS"});
            this.comboBox1.Location = new System.Drawing.Point(424, 307);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(190, 24);
            this.comboBox1.TabIndex = 11;
            // 
            // FrmControls
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 450);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtNewCourse);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSelectedCourses);
            this.Controls.Add(this.btnDisplay);
            this.Controls.Add(this.chkbList);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.ChkPlaying);
            this.Controls.Add(this.chkStudy);
            this.Name = "FrmControls";
            this.Text = "FrmControls";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkStudy;
        private System.Windows.Forms.CheckBox ChkPlaying;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.CheckedListBox chkbList;
        private System.Windows.Forms.Button btnDisplay;
        private System.Windows.Forms.Label lblSelectedCourses;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNewCourse;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}