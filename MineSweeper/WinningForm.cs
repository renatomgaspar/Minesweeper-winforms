using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MineSweeper
{
    public partial class WinningForm : Form
    {
        // Classe Jogador
        public class Player
        {
            public string Name { get; set; }
            public int Time { get; set; }
            public string GameType { get; set; }

        }

        XDocument xmlDoc;
        string path = "C:\\Users\\Renato-CET\\Desktop\\CET-TPSI\\UF5413 - Programação de computadores - orientada a objectos\\ProjetoFinal_RenatoGaspar\\minesweeperRatings.xml";
        Menu frm_menu = new Menu();
        frm_game frm_game;
        int secondsTime;
        string difficultyName;

        public WinningForm(Menu menu, frm_game game, int seconds, string difficulty)
        {
            InitializeComponent();
            frm_menu = menu;
            frm_game = game;
            difficultyName = difficulty;
            secondsTime = seconds;

            // Conversão dos segundos para minutos + segundos
            int minutes = seconds / 60;
            int secondsNew = seconds % 60;

            if (minutes == 0)
            {
                lbl_message.Text = "Congratulations you Won! You Finished the Game in \n" + secondsNew + " Seconds";
            }
            else
            {
                lbl_message.Text = "Congratulations you Won! You Finished the Game in \n" + minutes + " Minutes and " + secondsNew + " Seconds";
            }
        }

        private void btn_continuar_Click(object sender, EventArgs e)
        {
            // Validação para caso o utilizador tenha escrito nome guardar no ficheiro XML
            if (tb_name.Text != "")
            {
                xmlDoc = XDocument.Load(path);

                XElement players = xmlDoc.Element("players");

                XElement newPlayer = new XElement("player",
                    new XElement("name", tb_name.Text),
                    new XElement("time", secondsTime),
                    new XElement("gameType", difficultyName)
                    );

                players.Add(newPlayer); // Adicionar a informação ao XML
                xmlDoc.Save(path);
            }

            this.Close();
            frm_game.Close();

            frm_menu.Show();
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
