namespace Lab24
{
    partial class Form1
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
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.start1btn = new System.Windows.Forms.Button();
            this.start2btn = new System.Windows.Forms.Button();
            this.start3btn = new System.Windows.Forms.Button();
            this.stop1btn = new System.Windows.Forms.Button();
            this.stop2btn = new System.Windows.Forms.Button();
            this.stop3btn = new System.Windows.Forms.Button();
            this.startAllbtn = new System.Windows.Forms.Button();
            this.stopAllbtn = new System.Windows.Forms.Button();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            this.richTextBox3 = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(14, 12);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(333, 345);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // start1btn
            // 
            this.start1btn.Location = new System.Drawing.Point(12, 365);
            this.start1btn.Name = "start1btn";
            this.start1btn.Size = new System.Drawing.Size(335, 64);
            this.start1btn.TabIndex = 2;
            this.start1btn.Text = "Start 1 thread";
            this.start1btn.UseVisualStyleBackColor = true;
            this.start1btn.Click += new System.EventHandler(this.start1btn_Click);
            // 
            // start2btn
            // 
            this.start2btn.Location = new System.Drawing.Point(353, 365);
            this.start2btn.Name = "start2btn";
            this.start2btn.Size = new System.Drawing.Size(335, 64);
            this.start2btn.TabIndex = 3;
            this.start2btn.Text = "Start 2 thread";
            this.start2btn.UseVisualStyleBackColor = true;
            this.start2btn.Click += new System.EventHandler(this.start2btn_Click);
            // 
            // start3btn
            // 
            this.start3btn.Location = new System.Drawing.Point(694, 365);
            this.start3btn.Name = "start3btn";
            this.start3btn.Size = new System.Drawing.Size(335, 64);
            this.start3btn.TabIndex = 4;
            this.start3btn.Text = "Start 3 thread";
            this.start3btn.UseVisualStyleBackColor = true;
            this.start3btn.Click += new System.EventHandler(this.start3btn_Click);
            // 
            // stop1btn
            // 
            this.stop1btn.Location = new System.Drawing.Point(12, 435);
            this.stop1btn.Name = "stop1btn";
            this.stop1btn.Size = new System.Drawing.Size(335, 64);
            this.stop1btn.TabIndex = 5;
            this.stop1btn.Text = "Stop 1 thread";
            this.stop1btn.UseVisualStyleBackColor = true;
            this.stop1btn.Click += new System.EventHandler(this.stop1btn_Click);
            // 
            // stop2btn
            // 
            this.stop2btn.Location = new System.Drawing.Point(353, 435);
            this.stop2btn.Name = "stop2btn";
            this.stop2btn.Size = new System.Drawing.Size(335, 64);
            this.stop2btn.TabIndex = 6;
            this.stop2btn.Text = "Stop 2 thread";
            this.stop2btn.UseVisualStyleBackColor = true;
            this.stop2btn.Click += new System.EventHandler(this.stop2btn_Click);
            // 
            // stop3btn
            // 
            this.stop3btn.Location = new System.Drawing.Point(694, 435);
            this.stop3btn.Name = "stop3btn";
            this.stop3btn.Size = new System.Drawing.Size(335, 64);
            this.stop3btn.TabIndex = 7;
            this.stop3btn.Text = "Stop 3 thread";
            this.stop3btn.UseVisualStyleBackColor = true;
            this.stop3btn.Click += new System.EventHandler(this.stop3btn_Click);
            // 
            // startAllbtn
            // 
            this.startAllbtn.Location = new System.Drawing.Point(12, 505);
            this.startAllbtn.Name = "startAllbtn";
            this.startAllbtn.Size = new System.Drawing.Size(1015, 64);
            this.startAllbtn.TabIndex = 8;
            this.startAllbtn.Text = "Start ALL threads";
            this.startAllbtn.UseVisualStyleBackColor = true;
            this.startAllbtn.Click += new System.EventHandler(this.startAllbtn_Click);
            // 
            // stopAllbtn
            // 
            this.stopAllbtn.Location = new System.Drawing.Point(14, 575);
            this.stopAllbtn.Name = "stopAllbtn";
            this.stopAllbtn.Size = new System.Drawing.Size(1015, 64);
            this.stopAllbtn.TabIndex = 9;
            this.stopAllbtn.Text = "Stop ALL thread";
            this.stopAllbtn.UseVisualStyleBackColor = true;
            this.stopAllbtn.Click += new System.EventHandler(this.stopAllbtn_Click);
            // 
            // richTextBox2
            // 
            this.richTextBox2.Location = new System.Drawing.Point(353, 14);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.Size = new System.Drawing.Size(333, 345);
            this.richTextBox2.TabIndex = 10;
            this.richTextBox2.Text = "";
            // 
            // richTextBox3
            // 
            this.richTextBox3.Location = new System.Drawing.Point(694, 14);
            this.richTextBox3.Name = "richTextBox3";
            this.richTextBox3.Size = new System.Drawing.Size(333, 345);
            this.richTextBox3.TabIndex = 11;
            this.richTextBox3.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1052, 663);
            this.Controls.Add(this.richTextBox3);
            this.Controls.Add(this.richTextBox2);
            this.Controls.Add(this.stopAllbtn);
            this.Controls.Add(this.startAllbtn);
            this.Controls.Add(this.stop3btn);
            this.Controls.Add(this.stop2btn);
            this.Controls.Add(this.stop1btn);
            this.Controls.Add(this.start3btn);
            this.Controls.Add(this.start2btn);
            this.Controls.Add(this.start1btn);
            this.Controls.Add(this.richTextBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button start1btn;
        private System.Windows.Forms.Button start2btn;
        private System.Windows.Forms.Button start3btn;
        private System.Windows.Forms.Button stop1btn;
        private System.Windows.Forms.Button stop2btn;
        private System.Windows.Forms.Button stop3btn;
        private System.Windows.Forms.Button startAllbtn;
        private System.Windows.Forms.Button stopAllbtn;
        private System.Windows.Forms.RichTextBox richTextBox2;
        private System.Windows.Forms.RichTextBox richTextBox3;
    }
}

