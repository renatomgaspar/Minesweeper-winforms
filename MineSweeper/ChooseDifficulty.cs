using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MineSweeper
{
    public partial class ChooseDifficulty : Form
    {
        Menu frm_menu;
        public ChooseDifficulty(Menu menu)
        {
            frm_menu = menu;
            InitializeComponent();
        }

        private void lbl_beginner_Click(object sender, EventArgs e)
        {
            frm_game game = new frm_game(0, frm_menu);
            game.Show();

            this.Close();
        }

        private void lbl_intermediate_Click(object sender, EventArgs e)
        {
            frm_game game = new frm_game(1, frm_menu);
            game.Show();

            this.Close();
        }

        private void lbl_expert_Click(object sender, EventArgs e)
        {
            frm_game game = new frm_game(2, frm_menu);
            game.Show();

            this.Close();
        }

        // Função para desativar o botão X do formulário
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams; // Cria um objeto que contêm os parâmetros padrão da classe form
                const int CS_NOCLOSE = 0x200; // Atribui a a CS_NOCLOSE 0x200 (valor para desativar o botão fechar)
                cp.ClassStyle |= CS_NOCLOSE; // Adiciona o estilo sem afetar os outros que já existem
                return cp;
            }
        }
    }
}
