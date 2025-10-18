namespace BloodBank
{
    partial class Donner_form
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
            this.components = new System.ComponentModel.Container();
            this.labeltitle = new System.Windows.Forms.Label();
            this.labeldateofdonation = new System.Windows.Forms.Label();
            this.labelname = new System.Windows.Forms.Label();
            this.labelsurname = new System.Windows.Forms.Label();
            this.labelsocialid = new System.Windows.Forms.Label();
            this.labelphonenumber = new System.Windows.Forms.Label();
            this.labelemail = new System.Windows.Forms.Label();
            this.labelbloodtype = new System.Windows.Forms.Label();
            this.buttonsave = new System.Windows.Forms.Button();
            this.buttonmainmenu = new System.Windows.Forms.Button();
            this.buttonphoto = new System.Windows.Forms.Button();
            this.comboBoxbloodtype = new System.Windows.Forms.ComboBox();
            this.textBoxname = new System.Windows.Forms.TextBox();
            this.textBoxsurname = new System.Windows.Forms.TextBox();
            this.textBoxsocialid = new System.Windows.Forms.TextBox();
            this.textBoxphonenumber = new System.Windows.Forms.TextBox();
            this.textBoxemail = new System.Windows.Forms.TextBox();
            this.Labeldate = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labeltitle
            // 
            this.labeltitle.AutoSize = true;
            this.labeltitle.Font = new System.Drawing.Font("Modern No. 20", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeltitle.Location = new System.Drawing.Point(410, 26);
            this.labeltitle.Name = "labeltitle";
            this.labeltitle.Size = new System.Drawing.Size(318, 45);
            this.labeltitle.TabIndex = 0;
            this.labeltitle.Text = "Add a volunteer";
            // 
            // labeldateofdonation
            // 
            this.labeldateofdonation.AutoSize = true;
            this.labeldateofdonation.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeldateofdonation.Location = new System.Drawing.Point(126, 119);
            this.labeldateofdonation.Name = "labeldateofdonation";
            this.labeldateofdonation.Size = new System.Drawing.Size(181, 24);
            this.labeldateofdonation.TabIndex = 1;
            this.labeldateofdonation.Text = "Date of donation:";
            this.labeldateofdonation.Click += new System.EventHandler(this.labeldateofdonation_Click);
            // 
            // labelname
            // 
            this.labelname.AutoSize = true;
            this.labelname.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelname.Location = new System.Drawing.Point(126, 180);
            this.labelname.Name = "labelname";
            this.labelname.Size = new System.Drawing.Size(65, 24);
            this.labelname.TabIndex = 2;
            this.labelname.Text = "Name";
            this.labelname.Click += new System.EventHandler(this.labelname_Click);
            // 
            // labelsurname
            // 
            this.labelsurname.AutoSize = true;
            this.labelsurname.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelsurname.Location = new System.Drawing.Point(126, 241);
            this.labelsurname.Name = "labelsurname";
            this.labelsurname.Size = new System.Drawing.Size(97, 24);
            this.labelsurname.TabIndex = 3;
            this.labelsurname.Text = "Surname";
            this.labelsurname.Click += new System.EventHandler(this.labelsurname_Click);
            // 
            // labelsocialid
            // 
            this.labelsocialid.AutoSize = true;
            this.labelsocialid.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelsocialid.Location = new System.Drawing.Point(126, 292);
            this.labelsocialid.Name = "labelsocialid";
            this.labelsocialid.Size = new System.Drawing.Size(104, 24);
            this.labelsocialid.TabIndex = 4;
            this.labelsocialid.Text = "Social ID";
            this.labelsocialid.Click += new System.EventHandler(this.labelsocialid_Click);
            // 
            // labelphonenumber
            // 
            this.labelphonenumber.AutoSize = true;
            this.labelphonenumber.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelphonenumber.Location = new System.Drawing.Point(126, 353);
            this.labelphonenumber.Name = "labelphonenumber";
            this.labelphonenumber.Size = new System.Drawing.Size(155, 24);
            this.labelphonenumber.TabIndex = 5;
            this.labelphonenumber.Text = "Phone Number";
            this.labelphonenumber.Click += new System.EventHandler(this.labelphonenumber_Click);
            // 
            // labelemail
            // 
            this.labelemail.AutoSize = true;
            this.labelemail.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelemail.Location = new System.Drawing.Point(126, 409);
            this.labelemail.Name = "labelemail";
            this.labelemail.Size = new System.Drawing.Size(71, 24);
            this.labelemail.TabIndex = 6;
            this.labelemail.Text = "Email";
            this.labelemail.Click += new System.EventHandler(this.labelemail_Click);
            // 
            // labelbloodtype
            // 
            this.labelbloodtype.AutoSize = true;
            this.labelbloodtype.Font = new System.Drawing.Font("Modern No. 20", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelbloodtype.Location = new System.Drawing.Point(126, 463);
            this.labelbloodtype.Name = "labelbloodtype";
            this.labelbloodtype.Size = new System.Drawing.Size(122, 24);
            this.labelbloodtype.TabIndex = 7;
            this.labelbloodtype.Text = "Blood Type";
            this.labelbloodtype.Click += new System.EventHandler(this.labelbloodtype_Click);
            // 
            // buttonsave
            // 
            this.buttonsave.BackColor = System.Drawing.Color.Gray;
            this.buttonsave.Location = new System.Drawing.Point(120, 585);
            this.buttonsave.Name = "buttonsave";
            this.buttonsave.Size = new System.Drawing.Size(267, 40);
            this.buttonsave.TabIndex = 8;
            this.buttonsave.Text = "Save";
            this.buttonsave.UseVisualStyleBackColor = false;
            this.buttonsave.Click += new System.EventHandler(this.buttonsave_Click);
            // 
            // buttonmainmenu
            // 
            this.buttonmainmenu.BackColor = System.Drawing.Color.Gray;
            this.buttonmainmenu.Location = new System.Drawing.Point(735, 585);
            this.buttonmainmenu.Name = "buttonmainmenu";
            this.buttonmainmenu.Size = new System.Drawing.Size(294, 40);
            this.buttonmainmenu.TabIndex = 9;
            this.buttonmainmenu.Text = "Back to main menu";
            this.buttonmainmenu.UseVisualStyleBackColor = false;
            this.buttonmainmenu.Click += new System.EventHandler(this.button2_Click);
            // 
            // buttonphoto
            // 
            this.buttonphoto.Location = new System.Drawing.Point(835, 503);
            this.buttonphoto.Name = "buttonphoto";
            this.buttonphoto.Size = new System.Drawing.Size(121, 41);
            this.buttonphoto.TabIndex = 10;
            this.buttonphoto.Text = "Add photo";
            this.buttonphoto.UseVisualStyleBackColor = true;
            this.buttonphoto.Click += new System.EventHandler(this.buttonphoto_Click);
            // 
            // comboBoxbloodtype
            // 
            this.comboBoxbloodtype.FormattingEnabled = true;
            this.comboBoxbloodtype.Items.AddRange(new object[] {
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-",
            "O+",
            "O-"});
            this.comboBoxbloodtype.Location = new System.Drawing.Point(354, 463);
            this.comboBoxbloodtype.Name = "comboBoxbloodtype";
            this.comboBoxbloodtype.Size = new System.Drawing.Size(184, 28);
            this.comboBoxbloodtype.TabIndex = 11;
            this.comboBoxbloodtype.Text = "A+";
            this.comboBoxbloodtype.SelectedIndexChanged += new System.EventHandler(this.comboBoxbloodtype_SelectedIndexChanged);
            // 
            // textBoxname
            // 
            this.textBoxname.Location = new System.Drawing.Point(354, 177);
            this.textBoxname.Name = "textBoxname";
            this.textBoxname.Size = new System.Drawing.Size(184, 26);
            this.textBoxname.TabIndex = 12;
            this.textBoxname.TextChanged += new System.EventHandler(this.textBoxname_TextChanged);
            // 
            // textBoxsurname
            // 
            this.textBoxsurname.Location = new System.Drawing.Point(354, 235);
            this.textBoxsurname.Name = "textBoxsurname";
            this.textBoxsurname.Size = new System.Drawing.Size(184, 26);
            this.textBoxsurname.TabIndex = 13;
            this.textBoxsurname.TextChanged += new System.EventHandler(this.textBoxsurname_TextChanged);
            // 
            // textBoxsocialid
            // 
            this.textBoxsocialid.Location = new System.Drawing.Point(354, 299);
            this.textBoxsocialid.Name = "textBoxsocialid";
            this.textBoxsocialid.Size = new System.Drawing.Size(184, 26);
            this.textBoxsocialid.TabIndex = 14;
            this.textBoxsocialid.TextChanged += new System.EventHandler(this.textBoxsocialid_TextChanged);
            // 
            // textBoxphonenumber
            // 
            this.textBoxphonenumber.Location = new System.Drawing.Point(354, 350);
            this.textBoxphonenumber.Name = "textBoxphonenumber";
            this.textBoxphonenumber.Size = new System.Drawing.Size(184, 26);
            this.textBoxphonenumber.TabIndex = 15;
            this.textBoxphonenumber.Text = "+";
            this.textBoxphonenumber.TextChanged += new System.EventHandler(this.textBoxphonenumber_TextChanged);
            // 
            // textBoxemail
            // 
            this.textBoxemail.Location = new System.Drawing.Point(354, 411);
            this.textBoxemail.Name = "textBoxemail";
            this.textBoxemail.Size = new System.Drawing.Size(184, 26);
            this.textBoxemail.TabIndex = 16;
            this.textBoxemail.Text = "@gmail.com";
            this.textBoxemail.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // Labeldate
            // 
            this.Labeldate.AutoSize = true;
            this.Labeldate.Font = new System.Drawing.Font("Microsoft YaHei", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Labeldate.Location = new System.Drawing.Point(350, 119);
            this.Labeldate.Name = "Labeldate";
            this.Labeldate.Size = new System.Drawing.Size(0, 30);
            this.Labeldate.TabIndex = 17;
            this.Labeldate.Click += new System.EventHandler(this.LabelDate_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(692, 119);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(391, 364);
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Donner_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1177, 659);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Labeldate);
            this.Controls.Add(this.textBoxemail);
            this.Controls.Add(this.textBoxphonenumber);
            this.Controls.Add(this.textBoxsocialid);
            this.Controls.Add(this.textBoxsurname);
            this.Controls.Add(this.textBoxname);
            this.Controls.Add(this.comboBoxbloodtype);
            this.Controls.Add(this.buttonphoto);
            this.Controls.Add(this.buttonmainmenu);
            this.Controls.Add(this.buttonsave);
            this.Controls.Add(this.labelbloodtype);
            this.Controls.Add(this.labelemail);
            this.Controls.Add(this.labelphonenumber);
            this.Controls.Add(this.labelsocialid);
            this.Controls.Add(this.labelsurname);
            this.Controls.Add(this.labelname);
            this.Controls.Add(this.labeldateofdonation);
            this.Controls.Add(this.labeltitle);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Donner_form";
            this.Text = "Donner_form";
            this.Load += new System.EventHandler(this.Donner_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labeltitle;
        private System.Windows.Forms.Label labeldateofdonation;
        private System.Windows.Forms.Label labelname;
        private System.Windows.Forms.Label labelsurname;
        private System.Windows.Forms.Label labelsocialid;
        private System.Windows.Forms.Label labelphonenumber;
        private System.Windows.Forms.Label labelemail;
        private System.Windows.Forms.Label labelbloodtype;
        private System.Windows.Forms.Button buttonsave;
        private System.Windows.Forms.Button buttonmainmenu;
        private System.Windows.Forms.Button buttonphoto;
        private System.Windows.Forms.ComboBox comboBoxbloodtype;
        private System.Windows.Forms.TextBox textBoxname;
        private System.Windows.Forms.TextBox textBoxsurname;
        private System.Windows.Forms.TextBox textBoxsocialid;
        private System.Windows.Forms.TextBox textBoxphonenumber;
        private System.Windows.Forms.TextBox textBoxemail;
        private System.Windows.Forms.Label Labeldate;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
    }
}