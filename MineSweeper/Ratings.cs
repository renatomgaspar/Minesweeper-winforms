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
    public partial class frm_ratings : Form
    {
        public class Player
        {
            public string Name { get; set; }
            public int Time { get; set; }
            public string GameType { get; set; }

        }

        XDocument xmlDoc;
        private List<Player> playersList = new List<Player>();
        string path = "C:\\Users\\Renato-CET\\Desktop\\CET-TPSI\\UF5413 - Programação de computadores - orientada a objectos\\ProjetoFinal_RenatoGaspar\\minesweeperRatings.xml";
        Menu frm_menu = new Menu();

        public frm_ratings(Menu menu)
        {
            InitializeComponent();
            frm_menu = menu;
        }

        private void frm_ratings_Load(object sender, EventArgs e)
        {
            xmlDoc = XDocument.Load(path);

            // Lê os jogadores do ficheiro XML
            var players = from player in xmlDoc.Descendants("player")
                          select new Player
                          {
                              Name = player.Element("name").Value,
                              Time = Convert.ToInt32(player.Element("time").Value),
                              GameType = player.Element("gameType").Value,
                          };

            // Cria uma lista com todos os jogadores lidos
            foreach (var player in players)
            {
                playersList.Add(player);
            }

            // Lista o top 10 da categoria de jogo "Beginner"
            listByTypeOfGame("Beginner");
        }

        // Função para listar por cada tipo de jogo | Beginner, Intermediate ou Expert
        private void listByTypeOfGame(string type)
        {
            int countPlayers = 0, minutes, seconds;
            lb_ratings.Items.Clear();

            // Lista jogadores onde o tipo de jogo é igual ao parâmetro passado
            foreach (var player in playersList.Where(x => x.GameType == type).OrderBy(x => x.Time))
            {
                // Conversão de segundos para minutos e segundos
                minutes = player.Time / 60;
                seconds = player.Time % 60;

                if (minutes == 0)
                {
                    lb_ratings.Items.Add(countPlayers + 1 + "º " + player.Name + " | Time: " + seconds + " Seconds");
                }
                else
                {
                    lb_ratings.Items.Add(countPlayers + 1 + "º " + player.Name + " | Time: " + minutes + " Minutes " + seconds + " Seconds");
                }
                
                countPlayers++;

                // Listar apenas 10 jogadores
                if (countPlayers == 10)
                {

                    break;
                }
            }
        }

        private void btn_filterBeginner_Click(object sender, EventArgs e)
        {
            listByTypeOfGame("Beginner");
            btn_filterBeginner.BackColor = Color.DimGray;
            btn_filterIntermediate.BackColor = default;
            btn_filterExpert.BackColor = default;
        }

        private void btn_filterIntermediate_Click(object sender, EventArgs e)
        {
            listByTypeOfGame("Intermediate");
            btn_filterBeginner.BackColor = default;
            btn_filterIntermediate.BackColor = Color.DimGray;
            btn_filterExpert.BackColor = default;
        }

        private void btn_filterExpert_Click(object sender, EventArgs e)
        {
            listByTypeOfGame("Expert");
            btn_filterBeginner.BackColor = default;
            btn_filterIntermediate.BackColor = default;
            btn_filterExpert.BackColor = Color.DimGray;
        }

        // Voltar ao Menu
        private void pb_back_Click(object sender, EventArgs e)
        {
            this.Close();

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
