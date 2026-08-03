namespace MineSweeper
{
    partial class frm_ratings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_ratings));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_filterBeginner = new System.Windows.Forms.Button();
            this.btn_filterExpert = new System.Windows.Forms.Button();
            this.btn_filterIntermediate = new System.Windows.Forms.Button();
            this.lb_ratings = new System.Windows.Forms.ListBox();
            this.pb_back = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_back)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.pb_back);
            this.panel1.Controls.Add(this.label1);
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(-3, -4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(664, 86);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(194, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Ratings - Top 10";
            // 
            // btn_filterBeginner
            // 
            this.btn_filterBeginner.BackColor = System.Drawing.Color.DimGray;
            this.btn_filterBeginner.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_filterBeginner.ForeColor = System.Drawing.Color.ForestGreen;
            this.btn_filterBeginner.Location = new System.Drawing.Point(12, 88);
            this.btn_filterBeginner.Name = "btn_filterBeginner";
            this.btn_filterBeginner.Size = new System.Drawing.Size(208, 57);
            this.btn_filterBeginner.TabIndex = 1;
            this.btn_filterBeginner.Text = "Beginner";
            this.btn_filterBeginner.UseVisualStyleBackColor = false;
            this.btn_filterBeginner.Click += new System.EventHandler(this.btn_filterBeginner_Click);
            // 
            // btn_filterExpert
            // 
            this.btn_filterExpert.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_filterExpert.ForeColor = System.Drawing.Color.DarkRed;
            this.btn_filterExpert.Location = new System.Drawing.Point(440, 88);
            this.btn_filterExpert.Name = "btn_filterExpert";
            this.btn_filterExpert.Size = new System.Drawing.Size(208, 57);
            this.btn_filterExpert.TabIndex = 2;
            this.btn_filterExpert.Text = "Expert";
            this.btn_filterExpert.UseVisualStyleBackColor = true;
            this.btn_filterExpert.Click += new System.EventHandler(this.btn_filterExpert_Click);
            // 
            // btn_filterIntermediate
            // 
            this.btn_filterIntermediate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_filterIntermediate.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.btn_filterIntermediate.Location = new System.Drawing.Point(226, 88);
            this.btn_filterIntermediate.Name = "btn_filterIntermediate";
            this.btn_filterIntermediate.Size = new System.Drawing.Size(208, 57);
            this.btn_filterIntermediate.TabIndex = 3;
            this.btn_filterIntermediate.Text = "Intermediate";
            this.btn_filterIntermediate.UseVisualStyleBackColor = true;
            this.btn_filterIntermediate.Click += new System.EventHandler(this.btn_filterIntermediate_Click);
            // 
            // lb_ratings
            // 
            this.lb_ratings.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_ratings.FormattingEnabled = true;
            this.lb_ratings.ItemHeight = 29;
            this.lb_ratings.Location = new System.Drawing.Point(12, 165);
            this.lb_ratings.Name = "lb_ratings";
            this.lb_ratings.Size = new System.Drawing.Size(636, 352);
            this.lb_ratings.TabIndex = 4;
            // 
            // pb_back
            // 
            this.pb_back.Image = global::MineSweeper.Properties.Resources.arrowBack;
            this.pb_back.Location = new System.Drawing.Point(598, 20);
            this.pb_back.Name = "pb_back";
            this.pb_back.Size = new System.Drawing.Size(45, 51);
            this.pb_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_back.TabIndex = 5;
            this.pb_back.TabStop = false;
            this.pb_back.Click += new System.EventHandler(this.pb_back_Click);
            // 
            // frm_ratings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 525);
            this.Controls.Add(this.lb_ratings);
            this.Controls.Add(this.btn_filterIntermediate);
            this.Controls.Add(this.btn_filterExpert);
            this.Controls.Add(this.btn_filterBeginner);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_ratings";
            this.Text = "Ratings";
            this.Load += new System.EventHandler(this.frm_ratings_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_back)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_filterBeginner;
        private System.Windows.Forms.Button btn_filterExpert;
        private System.Windows.Forms.Button btn_filterIntermediate;
        private System.Windows.Forms.ListBox lb_ratings;
        private System.Windows.Forms.PictureBox pb_back;
    }
}