namespace MineSweeper
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Newgame = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_ratings = new System.Windows.Forms.Button();
            this.btn_howToPlay = new System.Windows.Forms.Button();
            this.btn_exit = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(62, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Minesweeper Menu";
            // 
            // btn_Newgame
            // 
            this.btn_Newgame.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Newgame.Location = new System.Drawing.Point(71, 75);
            this.btn_Newgame.Name = "btn_Newgame";
            this.btn_Newgame.Size = new System.Drawing.Size(285, 52);
            this.btn_Newgame.TabIndex = 1;
            this.btn_Newgame.Text = "New Game";
            this.btn_Newgame.UseVisualStyleBackColor = true;
            this.btn_Newgame.Click += new System.EventHandler(this.btn_Newgame_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-4, -13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(433, 74);
            this.panel1.TabIndex = 2;
            // 
            // btn_ratings
            // 
            this.btn_ratings.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ratings.Location = new System.Drawing.Point(71, 142);
            this.btn_ratings.Name = "btn_ratings";
            this.btn_ratings.Size = new System.Drawing.Size(285, 52);
            this.btn_ratings.TabIndex = 3;
            this.btn_ratings.Text = "Ratings";
            this.btn_ratings.UseVisualStyleBackColor = true;
            this.btn_ratings.Click += new System.EventHandler(this.btn_quals_Click);
            // 
            // btn_howToPlay
            // 
            this.btn_howToPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_howToPlay.Location = new System.Drawing.Point(71, 209);
            this.btn_howToPlay.Name = "btn_howToPlay";
            this.btn_howToPlay.Size = new System.Drawing.Size(285, 52);
            this.btn_howToPlay.TabIndex = 4;
            this.btn_howToPlay.Text = "How to Play";
            this.btn_howToPlay.UseVisualStyleBackColor = true;
            this.btn_howToPlay.Click += new System.EventHandler(this.btn_howToPlay_Click);
            // 
            // btn_exit
            // 
            this.btn_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_exit.Location = new System.Drawing.Point(71, 276);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(285, 52);
            this.btn_exit.TabIndex = 5;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 341);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.btn_howToPlay);
            this.Controls.Add(this.btn_ratings);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Newgame);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Menu";
            this.Text = "Menu";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Newgame;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_ratings;
        private System.Windows.Forms.Button btn_howToPlay;
        private System.Windows.Forms.Button btn_exit;
    }
}