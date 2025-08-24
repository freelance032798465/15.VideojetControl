namespace _15.VideojetControl
{
    partial class FormTemplate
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
            this.cbb_job = new System.Windows.Forms.ComboBox();
            this.bt_send = new System.Windows.Forms.Button();
            this.bt_device1 = new System.Windows.Forms.Button();
            this.bt_device2 = new System.Windows.Forms.Button();
            this.bt_device3 = new System.Windows.Forms.Button();
            this.bt_device4 = new System.Windows.Forms.Button();
            this.bt_device5 = new System.Windows.Forms.Button();
            this.bt_device9 = new System.Windows.Forms.Button();
            this.bt_device8 = new System.Windows.Forms.Button();
            this.bt_device7 = new System.Windows.Forms.Button();
            this.bt_device6 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_field1 = new System.Windows.Forms.TextBox();
            this.tb_data1 = new System.Windows.Forms.TextBox();
            this.tb_field2 = new System.Windows.Forms.TextBox();
            this.tb_data4 = new System.Windows.Forms.TextBox();
            this.tb_field4 = new System.Windows.Forms.TextBox();
            this.tb_data3 = new System.Windows.Forms.TextBox();
            this.tb_field3 = new System.Windows.Forms.TextBox();
            this.tb_data8 = new System.Windows.Forms.TextBox();
            this.tb_field8 = new System.Windows.Forms.TextBox();
            this.tb_data7 = new System.Windows.Forms.TextBox();
            this.tb_field7 = new System.Windows.Forms.TextBox();
            this.tb_data6 = new System.Windows.Forms.TextBox();
            this.tb_field6 = new System.Windows.Forms.TextBox();
            this.tb_data5 = new System.Windows.Forms.TextBox();
            this.tb_field5 = new System.Windows.Forms.TextBox();
            this.lb_result = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.bt_getJob = new System.Windows.Forms.Button();
            this.cbb_ip = new System.Windows.Forms.ComboBox();
            this.cbb_mon = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // cbb_job
            // 
            this.cbb_job.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbb_job.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbb_job.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_job.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbb_job.FormattingEnabled = true;
            this.cbb_job.Items.AddRange(new object[] {
            "Template"});
            this.cbb_job.Location = new System.Drawing.Point(281, 72);
            this.cbb_job.Name = "cbb_job";
            this.cbb_job.Size = new System.Drawing.Size(214, 26);
            this.cbb_job.TabIndex = 2;
            // 
            // bt_send
            // 
            this.bt_send.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_send.Location = new System.Drawing.Point(12, 12);
            this.bt_send.Name = "bt_send";
            this.bt_send.Size = new System.Drawing.Size(78, 36);
            this.bt_send.TabIndex = 3;
            this.bt_send.Text = "SEND JOB";
            this.bt_send.UseVisualStyleBackColor = true;
            this.bt_send.Click += new System.EventHandler(this.bt_send_Click);
            // 
            // bt_device1
            // 
            this.bt_device1.BackColor = System.Drawing.Color.White;
            this.bt_device1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device1.Location = new System.Drawing.Point(96, 12);
            this.bt_device1.Name = "bt_device1";
            this.bt_device1.Size = new System.Drawing.Size(39, 36);
            this.bt_device1.TabIndex = 4;
            this.bt_device1.Text = "1";
            this.bt_device1.UseVisualStyleBackColor = false;
            this.bt_device1.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device2
            // 
            this.bt_device2.BackColor = System.Drawing.Color.White;
            this.bt_device2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device2.Location = new System.Drawing.Point(141, 12);
            this.bt_device2.Name = "bt_device2";
            this.bt_device2.Size = new System.Drawing.Size(39, 36);
            this.bt_device2.TabIndex = 5;
            this.bt_device2.Text = "2";
            this.bt_device2.UseVisualStyleBackColor = false;
            this.bt_device2.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device3
            // 
            this.bt_device3.BackColor = System.Drawing.Color.White;
            this.bt_device3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device3.Location = new System.Drawing.Point(186, 12);
            this.bt_device3.Name = "bt_device3";
            this.bt_device3.Size = new System.Drawing.Size(39, 36);
            this.bt_device3.TabIndex = 6;
            this.bt_device3.Text = "3";
            this.bt_device3.UseVisualStyleBackColor = false;
            this.bt_device3.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device4
            // 
            this.bt_device4.BackColor = System.Drawing.Color.White;
            this.bt_device4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device4.Location = new System.Drawing.Point(231, 12);
            this.bt_device4.Name = "bt_device4";
            this.bt_device4.Size = new System.Drawing.Size(39, 36);
            this.bt_device4.TabIndex = 7;
            this.bt_device4.Text = "4";
            this.bt_device4.UseVisualStyleBackColor = false;
            this.bt_device4.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device5
            // 
            this.bt_device5.BackColor = System.Drawing.Color.White;
            this.bt_device5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device5.Location = new System.Drawing.Point(276, 12);
            this.bt_device5.Name = "bt_device5";
            this.bt_device5.Size = new System.Drawing.Size(39, 36);
            this.bt_device5.TabIndex = 8;
            this.bt_device5.Text = "5";
            this.bt_device5.UseVisualStyleBackColor = false;
            this.bt_device5.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device9
            // 
            this.bt_device9.BackColor = System.Drawing.Color.White;
            this.bt_device9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device9.Location = new System.Drawing.Point(456, 12);
            this.bt_device9.Name = "bt_device9";
            this.bt_device9.Size = new System.Drawing.Size(39, 36);
            this.bt_device9.TabIndex = 12;
            this.bt_device9.Text = "9";
            this.bt_device9.UseVisualStyleBackColor = false;
            this.bt_device9.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device8
            // 
            this.bt_device8.BackColor = System.Drawing.Color.White;
            this.bt_device8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device8.Location = new System.Drawing.Point(411, 12);
            this.bt_device8.Name = "bt_device8";
            this.bt_device8.Size = new System.Drawing.Size(39, 36);
            this.bt_device8.TabIndex = 11;
            this.bt_device8.Text = "8";
            this.bt_device8.UseVisualStyleBackColor = false;
            this.bt_device8.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device7
            // 
            this.bt_device7.BackColor = System.Drawing.Color.White;
            this.bt_device7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device7.Location = new System.Drawing.Point(366, 12);
            this.bt_device7.Name = "bt_device7";
            this.bt_device7.Size = new System.Drawing.Size(39, 36);
            this.bt_device7.TabIndex = 10;
            this.bt_device7.Text = "7";
            this.bt_device7.UseVisualStyleBackColor = false;
            this.bt_device7.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // bt_device6
            // 
            this.bt_device6.BackColor = System.Drawing.Color.White;
            this.bt_device6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_device6.Location = new System.Drawing.Point(321, 12);
            this.bt_device6.Name = "bt_device6";
            this.bt_device6.Size = new System.Drawing.Size(39, 36);
            this.bt_device6.TabIndex = 9;
            this.bt_device6.Text = "6";
            this.bt_device6.UseVisualStyleBackColor = false;
            this.bt_device6.Click += new System.EventHandler(this.bt_selectDevice_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(12, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Field Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(179, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 14;
            this.label2.Text = "Field Data";
            // 
            // tb_field1
            // 
            this.tb_field1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field1.Location = new System.Drawing.Point(12, 176);
            this.tb_field1.Name = "tb_field1";
            this.tb_field1.ReadOnly = true;
            this.tb_field1.Size = new System.Drawing.Size(164, 26);
            this.tb_field1.TabIndex = 15;
            this.tb_field1.Text = "DD";
            // 
            // tb_data1
            // 
            this.tb_data1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data1.Location = new System.Drawing.Point(182, 176);
            this.tb_data1.MaxLength = 2;
            this.tb_data1.Name = "tb_data1";
            this.tb_data1.Size = new System.Drawing.Size(309, 26);
            this.tb_data1.TabIndex = 16;
            this.tb_data1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_data1_KeyPress);
            // 
            // tb_field2
            // 
            this.tb_field2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field2.Location = new System.Drawing.Point(12, 219);
            this.tb_field2.Name = "tb_field2";
            this.tb_field2.ReadOnly = true;
            this.tb_field2.Size = new System.Drawing.Size(164, 26);
            this.tb_field2.TabIndex = 17;
            this.tb_field2.Text = "MON";
            // 
            // tb_data4
            // 
            this.tb_data4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data4.Location = new System.Drawing.Point(182, 307);
            this.tb_data4.Name = "tb_data4";
            this.tb_data4.Size = new System.Drawing.Size(309, 26);
            this.tb_data4.TabIndex = 22;
            this.tb_data4.Visible = false;
            // 
            // tb_field4
            // 
            this.tb_field4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field4.Location = new System.Drawing.Point(12, 307);
            this.tb_field4.Name = "tb_field4";
            this.tb_field4.ReadOnly = true;
            this.tb_field4.Size = new System.Drawing.Size(164, 26);
            this.tb_field4.TabIndex = 21;
            this.tb_field4.Visible = false;
            // 
            // tb_data3
            // 
            this.tb_data3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data3.Location = new System.Drawing.Point(182, 264);
            this.tb_data3.MaxLength = 4;
            this.tb_data3.Name = "tb_data3";
            this.tb_data3.Size = new System.Drawing.Size(309, 26);
            this.tb_data3.TabIndex = 20;
            this.tb_data3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_data1_KeyPress);
            // 
            // tb_field3
            // 
            this.tb_field3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field3.Location = new System.Drawing.Point(12, 264);
            this.tb_field3.Name = "tb_field3";
            this.tb_field3.ReadOnly = true;
            this.tb_field3.Size = new System.Drawing.Size(164, 26);
            this.tb_field3.TabIndex = 19;
            this.tb_field3.Text = "YEAR";
            // 
            // tb_data8
            // 
            this.tb_data8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data8.Location = new System.Drawing.Point(182, 484);
            this.tb_data8.Name = "tb_data8";
            this.tb_data8.Size = new System.Drawing.Size(309, 26);
            this.tb_data8.TabIndex = 30;
            this.tb_data8.Visible = false;
            // 
            // tb_field8
            // 
            this.tb_field8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field8.Location = new System.Drawing.Point(12, 484);
            this.tb_field8.Name = "tb_field8";
            this.tb_field8.ReadOnly = true;
            this.tb_field8.Size = new System.Drawing.Size(164, 26);
            this.tb_field8.TabIndex = 29;
            this.tb_field8.Visible = false;
            // 
            // tb_data7
            // 
            this.tb_data7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data7.Location = new System.Drawing.Point(182, 441);
            this.tb_data7.Name = "tb_data7";
            this.tb_data7.Size = new System.Drawing.Size(309, 26);
            this.tb_data7.TabIndex = 28;
            this.tb_data7.Visible = false;
            // 
            // tb_field7
            // 
            this.tb_field7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field7.Location = new System.Drawing.Point(12, 441);
            this.tb_field7.Name = "tb_field7";
            this.tb_field7.ReadOnly = true;
            this.tb_field7.Size = new System.Drawing.Size(164, 26);
            this.tb_field7.TabIndex = 27;
            this.tb_field7.Visible = false;
            // 
            // tb_data6
            // 
            this.tb_data6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data6.Location = new System.Drawing.Point(182, 396);
            this.tb_data6.Name = "tb_data6";
            this.tb_data6.Size = new System.Drawing.Size(309, 26);
            this.tb_data6.TabIndex = 26;
            this.tb_data6.Visible = false;
            // 
            // tb_field6
            // 
            this.tb_field6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field6.Location = new System.Drawing.Point(12, 396);
            this.tb_field6.Name = "tb_field6";
            this.tb_field6.ReadOnly = true;
            this.tb_field6.Size = new System.Drawing.Size(164, 26);
            this.tb_field6.TabIndex = 25;
            this.tb_field6.Visible = false;
            // 
            // tb_data5
            // 
            this.tb_data5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_data5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_data5.Location = new System.Drawing.Point(182, 353);
            this.tb_data5.Name = "tb_data5";
            this.tb_data5.Size = new System.Drawing.Size(309, 26);
            this.tb_data5.TabIndex = 24;
            this.tb_data5.Visible = false;
            // 
            // tb_field5
            // 
            this.tb_field5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_field5.Location = new System.Drawing.Point(12, 353);
            this.tb_field5.Name = "tb_field5";
            this.tb_field5.ReadOnly = true;
            this.tb_field5.Size = new System.Drawing.Size(164, 26);
            this.tb_field5.TabIndex = 23;
            this.tb_field5.Visible = false;
            // 
            // lb_result
            // 
            this.lb_result.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.lb_result.Location = new System.Drawing.Point(13, 101);
            this.lb_result.Name = "lb_result";
            this.lb_result.Size = new System.Drawing.Size(482, 35);
            this.lb_result.TabIndex = 31;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(487, 13);
            this.label3.TabIndex = 32;
            this.label3.Text = "________________________________________________________________________________";
            // 
            // bt_getJob
            // 
            this.bt_getJob.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_getJob.Location = new System.Drawing.Point(210, 72);
            this.bt_getJob.Name = "bt_getJob";
            this.bt_getJob.Size = new System.Drawing.Size(65, 26);
            this.bt_getJob.TabIndex = 1;
            this.bt_getJob.Text = "GET JOB";
            this.bt_getJob.UseVisualStyleBackColor = true;
            this.bt_getJob.Visible = false;
            // 
            // cbb_ip
            // 
            this.cbb_ip.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbb_ip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_ip.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbb_ip.FormattingEnabled = true;
            this.cbb_ip.Location = new System.Drawing.Point(12, 72);
            this.cbb_ip.Name = "cbb_ip";
            this.cbb_ip.Size = new System.Drawing.Size(192, 26);
            this.cbb_ip.TabIndex = 0;
            this.cbb_ip.Visible = false;
            // 
            // cbb_mon
            // 
            this.cbb_mon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbb_mon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbb_mon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_mon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbb_mon.FormattingEnabled = true;
            this.cbb_mon.Items.AddRange(new object[] {
            "JAN",
            "FEB",
            "MAR",
            "APR",
            "MAY",
            "JUN",
            "JUL",
            "AUG",
            "SEP",
            "OCT",
            "NOV",
            "DEC"});
            this.cbb_mon.Location = new System.Drawing.Point(183, 220);
            this.cbb_mon.Name = "cbb_mon";
            this.cbb_mon.Size = new System.Drawing.Size(308, 26);
            this.cbb_mon.TabIndex = 33;
            // 
            // FormTemplate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(507, 522);
            this.Controls.Add(this.cbb_mon);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lb_result);
            this.Controls.Add(this.tb_data8);
            this.Controls.Add(this.tb_field8);
            this.Controls.Add(this.tb_data7);
            this.Controls.Add(this.tb_field7);
            this.Controls.Add(this.tb_data6);
            this.Controls.Add(this.tb_field6);
            this.Controls.Add(this.tb_data5);
            this.Controls.Add(this.tb_field5);
            this.Controls.Add(this.tb_data4);
            this.Controls.Add(this.tb_field4);
            this.Controls.Add(this.tb_data3);
            this.Controls.Add(this.tb_field3);
            this.Controls.Add(this.tb_field2);
            this.Controls.Add(this.tb_data1);
            this.Controls.Add(this.tb_field1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_device9);
            this.Controls.Add(this.bt_device8);
            this.Controls.Add(this.bt_device7);
            this.Controls.Add(this.bt_device6);
            this.Controls.Add(this.bt_device5);
            this.Controls.Add(this.bt_device4);
            this.Controls.Add(this.bt_device3);
            this.Controls.Add(this.bt_device2);
            this.Controls.Add(this.bt_device1);
            this.Controls.Add(this.bt_send);
            this.Controls.Add(this.cbb_job);
            this.Controls.Add(this.bt_getJob);
            this.Controls.Add(this.cbb_ip);
            this.Name = "FormTemplate";
            this.Text = "FormJob";
            this.Load += new System.EventHandler(this.FormJob_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button bt_send;
        private System.Windows.Forms.Button bt_device1;
        private System.Windows.Forms.Button bt_device2;
        private System.Windows.Forms.Button bt_device3;
        private System.Windows.Forms.Button bt_device4;
        private System.Windows.Forms.Button bt_device5;
        private System.Windows.Forms.Button bt_device9;
        private System.Windows.Forms.Button bt_device8;
        private System.Windows.Forms.Button bt_device7;
        private System.Windows.Forms.Button bt_device6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_field1;
        private System.Windows.Forms.TextBox tb_data1;
        private System.Windows.Forms.TextBox tb_field2;
        private System.Windows.Forms.TextBox tb_data4;
        private System.Windows.Forms.TextBox tb_field4;
        private System.Windows.Forms.TextBox tb_data3;
        private System.Windows.Forms.TextBox tb_field3;
        private System.Windows.Forms.TextBox tb_data8;
        private System.Windows.Forms.TextBox tb_field8;
        private System.Windows.Forms.TextBox tb_data7;
        private System.Windows.Forms.TextBox tb_field7;
        private System.Windows.Forms.TextBox tb_data6;
        private System.Windows.Forms.TextBox tb_field6;
        private System.Windows.Forms.TextBox tb_data5;
        private System.Windows.Forms.TextBox tb_field5;
        private System.Windows.Forms.Label lb_result;
        private System.Windows.Forms.ComboBox cbb_job;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button bt_getJob;
        public System.Windows.Forms.ComboBox cbb_ip;
        public System.Windows.Forms.ComboBox cbb_mon;
    }
}