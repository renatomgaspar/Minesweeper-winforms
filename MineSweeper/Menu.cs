using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MineSweeper
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_Newgame_Click(object sender, EventArgs e)
        {
            ChooseDifficulty difficulty = new ChooseDifficulty(this);
            difficulty.Show();

            this.Hide();
        }

        private void btn_quals_Click(object sender, EventArgs e)
        {
            frm_ratings ratings = new frm_ratings(this);
            ratings.Show();

            this.Hide();
        }

        private void btn_howToPlay_Click(object sender, EventArgs e)
        {
            MessageBox.Show("How to Play Minesweeper\r\n\r\nObjective:The goal of Minesweeper is to clear the board without detonating any mines. You win by uncovering all non-mine tiles while carefully avoiding the mines.\r\n\r\nGameplay Instructions:\r\n\r\nStarting the Game:\r\n\r\nClick on any tile to start. Your first click is always safe and will reveal a number or an empty space.\r\n\r\nUnderstanding Numbers:\r\n\r\nEach number on a tile represents the number of mines in the surrounding eight tiles (including diagonals).\r\n\r\nExample: If a tile shows \"3,\" there are three mines in the adjacent tiles.\r\n\r\nFlagging Mines:\r\n\r\nIf you suspect a tile contains a mine, right-click on it (or use the flag button) to mark it with a flag. This helps keep track of potential mines.\r\n\r\nRevealing Safe Tiles:\r\n\r\nClicking on an empty tile (with zero mines nearby) will automatically reveal a larger area until numbers appear.\r\n\r\nWinning and Losing:\r\n\r\nYou win when all safe tiles are revealed.\r\n\r\nYou lose if you click on a mine, which ends the game immediately.", "How to Play Minesweeper", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
