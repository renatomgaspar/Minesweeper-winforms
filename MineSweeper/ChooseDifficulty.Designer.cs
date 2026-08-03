namespace MineSweeper
{
    partial class ChooseDifficulty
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChooseDifficulty));
            this.lbl_beginner = new System.Windows.Forms.Label();
            this.lbl_title = new System.Windows.Forms.Label();
            this.lbl_intermediate = new System.Windows.Forms.Label();
            this.lbl_expert = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_beginner
            // 
            this.lbl_beginner.AutoSize = true;
            this.lbl_beginner.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_beginner.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbl_beginner.Location = new System.Drawing.Point(45, 54);
            this.lbl_beginner.Name = "lbl_beginner";
            this.lbl_beginner.Size = new System.Drawing.Size(303, 29);
            this.lbl_beginner.TabIndex = 0;
            this.lbl_beginner.Text = "Beginner (9x9, 10 Mines)";
            this.lbl_beginner.Click += new System.EventHandler(this.lbl_beginner_Click);
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_title.Location = new System.Drawing.Point(12, 9);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(119, 29);
            this.lbl_title.TabIndex = 1;
            this.lbl_title.Text = "Difficulty:";
            // 
            // lbl_intermediate
            // 
            this.lbl_intermediate.AutoSize = true;
            this.lbl_intermediate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_intermediate.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lbl_intermediate.Location = new System.Drawing.Point(45, 106);
            this.lbl_intermediate.Name = "lbl_intermediate";
            this.lbl_intermediate.Size = new System.Drawing.Size(371, 29);
            this.lbl_intermediate.TabIndex = 2;
            this.lbl_intermediate.Text = "Intermediate (16x16, 40 Mines)";
            this.lbl_intermediate.Click += new System.EventHandler(this.lbl_intermediate_Click);
            // 
            // lbl_expert
            // 
            this.lbl_expert.AutoSize = true;
            this.lbl_expert.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_expert.ForeColor = System.Drawing.Color.DarkRed;
            this.lbl_expert.Location = new System.Drawing.Point(45, 155);
            this.lbl_expert.Name = "lbl_expert";
            this.lbl_expert.Size = new System.Drawing.Size(300, 29);
            this.lbl_expert.TabIndex = 3;
            this.lbl_expert.Text = "Expert (30x16, 99 Mines)";
            this.lbl_expert.Click += new System.EventHandler(this.lbl_expert_Click);
            // 
            // ChooseDifficulty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 216);
            this.Controls.Add(this.lbl_expert);
            this.Controls.Add(this.lbl_intermediate);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.lbl_beginner);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ChooseDifficulty";
            this.Text = "Choose Difficulty";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_beginner;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_intermediate;
        private System.Windows.Forms.Label lbl_expert;
    }
}