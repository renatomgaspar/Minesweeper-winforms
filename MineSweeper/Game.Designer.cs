namespace MineSweeper
{
    partial class frm_game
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_game));
            this.pnl_board = new System.Windows.Forms.Panel();
            this.pnl_infos = new System.Windows.Forms.Panel();
            this.pb_back = new System.Windows.Forms.PictureBox();
            this.lbl_timer = new System.Windows.Forms.Label();
            this.lbl_numFlags = new System.Windows.Forms.Label();
            this.pb_timer = new System.Windows.Forms.PictureBox();
            this.pb_flag = new System.Windows.Forms.PictureBox();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.btn_win = new System.Windows.Forms.Button();
            this.pnl_infos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_timer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_flag)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_board
            // 
            this.pnl_board.Location = new System.Drawing.Point(12, 86);
            this.pnl_board.Name = "pnl_board";
            this.pnl_board.Size = new System.Drawing.Size(563, 488);
            this.pnl_board.TabIndex = 0;
            // 
            // pnl_infos
            // 
            this.pnl_infos.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnl_infos.Controls.Add(this.btn_win);
            this.pnl_infos.Controls.Add(this.pb_back);
            this.pnl_infos.Controls.Add(this.lbl_timer);
            this.pnl_infos.Controls.Add(this.lbl_numFlags);
            this.pnl_infos.Controls.Add(this.pb_timer);
            this.pnl_infos.Controls.Add(this.pb_flag);
            this.pnl_infos.Location = new System.Drawing.Point(-4, -6);
            this.pnl_infos.Name = "pnl_infos";
            this.pnl_infos.Size = new System.Drawing.Size(596, 86);
            this.pnl_infos.TabIndex = 1;
            // 
            // pb_back
            // 
            this.pb_back.Image = global::MineSweeper.Properties.Resources.arrowBack;
            this.pb_back.Location = new System.Drawing.Point(507, 22);
            this.pb_back.Name = "pb_back";
            this.pb_back.Size = new System.Drawing.Size(45, 51);
            this.pb_back.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_back.TabIndex = 4;
            this.pb_back.TabStop = false;
            this.pb_back.Click += new System.EventHandler(this.pb_back_Click);
            // 
            // lbl_timer
            // 
            this.lbl_timer.AutoSize = true;
            this.lbl_timer.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_timer.ForeColor = System.Drawing.Color.White;
            this.lbl_timer.Location = new System.Drawing.Point(390, 31);
            this.lbl_timer.Name = "lbl_timer";
            this.lbl_timer.Size = new System.Drawing.Size(36, 38);
            this.lbl_timer.TabIndex = 3;
            this.lbl_timer.Text = "0";
            // 
            // lbl_numFlags
            // 
            this.lbl_numFlags.AutoSize = true;
            this.lbl_numFlags.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_numFlags.ForeColor = System.Drawing.Color.White;
            this.lbl_numFlags.Location = new System.Drawing.Point(203, 29);
            this.lbl_numFlags.Name = "lbl_numFlags";
            this.lbl_numFlags.Size = new System.Drawing.Size(36, 38);
            this.lbl_numFlags.TabIndex = 2;
            this.lbl_numFlags.Text = "0";
            // 
            // pb_timer
            // 
            this.pb_timer.Image = global::MineSweeper.Properties.Resources.timer;
            this.pb_timer.Location = new System.Drawing.Point(318, 18);
            this.pb_timer.Name = "pb_timer";
            this.pb_timer.Size = new System.Drawing.Size(60, 56);
            this.pb_timer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_timer.TabIndex = 1;
            this.pb_timer.TabStop = false;
            // 
            // pb_flag
            // 
            this.pb_flag.Image = global::MineSweeper.Properties.Resources.flag;
            this.pb_flag.Location = new System.Drawing.Point(141, 18);
            this.pb_flag.Name = "pb_flag";
            this.pb_flag.Size = new System.Drawing.Size(56, 56);
            this.pb_flag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_flag.TabIndex = 0;
            this.pb_flag.TabStop = false;
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // btn_win
            // 
            this.btn_win.Location = new System.Drawing.Point(16, 18);
            this.btn_win.Name = "btn_win";
            this.btn_win.Size = new System.Drawing.Size(57, 56);
            this.btn_win.TabIndex = 0;
            this.btn_win.UseVisualStyleBackColor = true;
            this.btn_win.Click += new System.EventHandler(this.btn_win_Click);
            // 
            // frm_game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 586);
            this.Controls.Add(this.pnl_infos);
            this.Controls.Add(this.pnl_board);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_game";
            this.Text = "Minesweeper";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnl_infos.ResumeLayout(false);
            this.pnl_infos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_timer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_flag)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_board;
        private System.Windows.Forms.Panel pnl_infos;
        private System.Windows.Forms.PictureBox pb_flag;
        private System.Windows.Forms.PictureBox pb_timer;
        private System.Windows.Forms.Label lbl_timer;
        private System.Windows.Forms.Label lbl_numFlags;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.PictureBox pb_back;
        private System.Windows.Forms.Button btn_win;
    }
}

