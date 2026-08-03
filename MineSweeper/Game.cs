using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace MineSweeper
{
    public partial class frm_game : Form
    {
        // Dificuldade | 0 -> Beginner | 1 -> Intermediate | 2 -> Expert
        //  Positions[line][column] = 0 -> Fechado || Positions[line][column] = 1 -> Bomba | Positions[line][column] = 2 -> Aberto
        Button[,] BoardButtonList = new Button[0, 0]; // Declarar matriz bidimensional para armazenar os botões do campo de jogo
        byte[,] BoardValues = new byte[0, 0];
        int flagsCount = 0, numBombs;
        int secondsTime = 0;
        Menu frm_menu;
        SoundPlayer sound_player;

        public frm_game(int difficulty, Menu menu)
        {
            frm_menu = menu;
            InitializeComponent();

            switch (difficulty)
            {
                case 0:
                    BoardButtonList = new Button[9, 9]; // Declarar matriz bidimensional para armazenar os botões do campo de jogo
                    BoardValues = new byte[9, 9];
                    flagsCount = 10;
                    numBombs = 10;

                    GenerateGameBoard(9, 9, 45);
                    GenerateBombs(9, 9, numBombs);

                    break;
                case 1:
                    BoardButtonList = new Button[16, 16]; 
                    BoardValues = new byte[16, 16];
                    flagsCount = 40;
                    numBombs = 40;

                    GenerateGameBoard(16, 16, 37);
                    GenerateBombs(16, 16, numBombs);

                    break;
                case 2:
                    BoardButtonList = new Button[16, 30];
                    BoardValues = new byte[16, 30];
                    flagsCount = 99;
                    numBombs = 99;

                    GenerateGameBoard(16, 30, 34);
                    GenerateBombs(16, 30, numBombs);

                    break;
                default:
                    break;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ajustar formulário para cada dificuldade
            switch (flagsCount)
            {
                case 10:
                    this.Size = new Size(438, 520);
                    pnl_board.Size = new Size(450, 450);

                    break;
                case 40:
                    this.Size = new Size(626, 707);
                    pnl_board.Size = new Size(950, 950);
                    pnl_infos.Size = new Size(630, 70);

                    pb_flag.Location = new Point(175, 14);
                    pb_timer.Location = new Point(355, 14);
                    pb_back.Location = new Point(566, 18);
                    lbl_numFlags.Location = new Point(220, 24);
                    lbl_timer.Location = new Point(403, 24);

                    break;
                case 99:
                    this.Size = new Size(1053, 658);
                    pnl_board.Size = new Size(1201, 723);
                    pnl_infos.Size = new Size(1060, 70);

                    pb_flag.Location = new Point(300, 14);
                    pb_timer.Location = new Point(615, 14);
                    pb_back.Location = new Point(985, 18);
                    lbl_numFlags.Location = new Point(341, 24);
                    lbl_timer.Location = new Point(659, 24);

                    break;
                default:
                    break;
            }
        }

        // Função para gerar o tabuleiro do jogo (botões)
        private void GenerateGameBoard(int xNumber, int yNumber, int buttonSize)
        {
            int xLocation = 0;
            int yLocation = 0;

            for (int i = 0; i < xNumber; i++)
            {
                for (int j = 0; j < yNumber; j++)
                {
                    // Declarar novo botão com algumas propriedades definidas
                    Button newBtn = new Button();
                    newBtn.Parent = pnl_board;
                    newBtn.Location = new Point(xLocation, yLocation);
                    newBtn.Size = new Size(buttonSize, buttonSize);
                    newBtn.Tag = i + "," + j;

                    // Design
                    newBtn.FlatStyle = FlatStyle.Flat;
                    newBtn.Font = new Font("Microsoft Sans Serif", 14, FontStyle.Bold);
                    newBtn.ForeColor = Color.White;
                    if (i % 2 == 0 && j % 2 == 0 || i % 2 != 0 && j % 2 != 0)
                    {
                        newBtn.BackColor = Color.DarkGreen;
                    }
                    else
                    {
                        newBtn.BackColor = Color.Green;
                    }
                    newBtn.TabStop = false;
                    newBtn.FlatAppearance.BorderSize = 0;
                    newBtn.BackgroundImageLayout = ImageLayout.Stretch;

                    newBtn.MouseDown += BtnClick; // Ativar o evento click do botão
                    pnl_board.Controls.Add(newBtn);
                    BoardButtonList[i, j] = newBtn;

                    xLocation += buttonSize; // Avança a posição do próximo botão

                    // Inicializar o Valor do Array de lógica tudo a 0
                    BoardValues[i, j] = 0;
                }

                // Volta para a coluna um e acrescenta uma nova linha
                xLocation = 0;
                yLocation += buttonSize; 
            }

            lbl_numFlags.Text = flagsCount.ToString();
        }

        // Função para gerar as bombas
        private void GenerateBombs(int xNumber, int yNumber, int bombsByDifficulty)
        {
            Random num = new Random();
            int countBombs = 0, line, column;

            while (countBombs < bombsByDifficulty)
            {
                line = num.Next(xNumber);
                column = num.Next(yNumber);

                // Validação para apenas colocar num botão onde não tenha bomba
                if (BoardValues[line, column] != 1)
                {
                    BoardValues[line, column] = 1; // Colocar bomba no local escolhido aleatoriamente
                    countBombs++;
                }
            }
        }

        private void BtnClick(object sender, MouseEventArgs e)
        {
            Button clickedButton = sender as Button;
            string[] indices = clickedButton.Tag.ToString().Split(','); // Criar um array com duas posições | 1 -> x 2 -> y
            int xPosition = int.Parse(indices[0]);
            int yPosition = int.Parse(indices[1]);
            gameTimer.Start();

            if (e.Button == MouseButtons.Left && clickedButton.BackgroundImage == null)
            {
                if (BoardValues[xPosition, yPosition] == 1)
                {
                    sound_player = new SoundPlayer("bombExplosion.wav"); // Reproduz o som de pisar numa bomba
                    sound_player.Play();
                    clickedButton.BackgroundImage = Properties.Resources.bomb;
                    clickedButton.BackColor = Color.DarkRed;
                    showBombs(numBombs);

                    gameTimer.Stop();
                    MessageBox.Show("You Stepped on a Mine! Game Over!", "Game Over!", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    this.Close();

                    frm_menu.Show();
                }
                else
                {
                    sound_player = new SoundPlayer("grass.wav"); // Reproduz o som de abrir um botão
                    sound_player.Play();
                    if (clickedButton.BackColor == Color.DarkGreen)
                    {
                        clickedButton.BackColor = Color.FromArgb(148, 124, 103);
                    }
                    else
                    {
                        clickedButton.BackColor = Color.FromArgb(194, 160, 129);
                    }
                    BoardValues[xPosition, yPosition] = 2;
                    validateAdjacentPositions(clickedButton);

                    checkGameWinner(numBombs); // Verificar se o utilizar terminou o jogo com sucesso
                }

                clickedButton.MouseDown -= BtnClick;
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Validaçáo para garantir que apenas pode ser colocado em botões que ainda não foram abertos
                if (BoardValues[xPosition, yPosition] != 2)
                {
                    if (clickedButton.BackgroundImage == null && flagsCount > 0)
                    {
                        sound_player = new SoundPlayer("pop_in.wav"); // Reproduz o som de colocar a bandeira
                        sound_player.Play();
                        clickedButton.BackgroundImage = Properties.Resources.flag;
                        flagsCount--;
                        lbl_numFlags.Text = flagsCount.ToString();
                    }
                    else if (clickedButton.BackgroundImage != null)
                    {
                        sound_player = new SoundPlayer("pop_out.wav"); // Reproduz o som de retirar a bandeira
                        sound_player.Play();
                        clickedButton.BackgroundImage = null;
                        flagsCount++;
                        lbl_numFlags.Text = flagsCount.ToString();
                    }
                }
            }
        }

        // Função para validar e verificar se o botão que foi clicado tem bombas adjacentes
        private void validateAdjacentPositions(object sender)
        {
            Button clickedButton = sender as Button;
            string[] indices = clickedButton.Tag.ToString().Split(','); // Criar um array com duas posições | 1 -> x 2 -> y
            int xPosition = int.Parse(indices[0]);
            int yPosition = int.Parse(indices[1]);
            int countBombs = 0;

            // Precorre todos os botões adjacentes
            for (int i = -1; i < 2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    try
                    {
                        // Caso seja bomba contabiliza mais 1 na variavel
                        if (BoardValues[xPosition + i, yPosition + j] == 1)
                        {
                            countBombs++;

                        }
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }

            // Caso existam bombas vai escrever o número de bombas contadas e dependendo do número escreve com cor diferentes
            if (countBombs != 0)
            {
                // Escolha de Cor de Texto tendo em conta o número de bombas adjacentes
                switch (countBombs)
                {
                    case 1:
                        clickedButton.ForeColor = Color.LightBlue;

                        break;
                    case 2:
                        clickedButton.ForeColor = Color.LightGreen;

                        break;
                    case 3:
                        clickedButton.ForeColor = Color.Red;

                        break;
                    case 4:
                        clickedButton.ForeColor = Color.DarkBlue;

                        break;
                    case 5:
                        clickedButton.ForeColor = Color.DarkRed;

                        break;
                    case 6:
                        clickedButton.ForeColor = Color.Aqua;

                        break;
                    case 7:
                        clickedButton.ForeColor = Color.Black;

                        break;
                    case 8:
                        clickedButton.ForeColor = Color.Gray;

                        break;
                    default:
                        break;
                }

                clickedButton.Text = countBombs.ToString();
            }
        }

        // Função para verificar se o utilizador venceu
        private void checkGameWinner(int numBombs)
        {
            int countClosedSpace = 0;

            // Switch para verificar qual a dificuldade de jogo atual
            switch (numBombs)
            {
                case 10:
                    // Precorre todos os botões
                    for (int i = 0; i < 9; i++)
                    {
                        for (int j = 0; j < 9; j++)
                        {
                            // Caso esteja um botão ainda por abrir conta +1
                            if (BoardValues[i, j] == 0)
                            {
                                countClosedSpace++;
                            }
                        }
                    }

                    // Caso já não existam botões por abrir quer isto dizer que o utilizador venceu
                    if (countClosedSpace == 0)
                    {
                        gameTimer.Stop();
                        showBombs(numBombs);
                        sound_player = new SoundPlayer("win.wav");
                        sound_player.Play();

                        WinningForm frm_winning = new WinningForm(frm_menu, this, secondsTime, "Beginner");
                        frm_winning.Show();

                        pb_back.Enabled = false;
                        pnl_board.Enabled = false;
                    }

                    break;
                case 40:
                    for (int i = 0; i < 16; i++)
                    {
                        for (int j = 0; j < 16; j++)
                        {
                            if (BoardValues[i, j] == 0)
                            {
                                countClosedSpace++;
                            }
                        }
                    }

                    if (countClosedSpace == 0)
                    {
                        gameTimer.Stop();
                        showBombs(numBombs);
                        sound_player = new SoundPlayer("win.wav"); // Reproduz o som de vitório
                        sound_player.Play();

                        WinningForm frm_winning = new WinningForm(frm_menu, this, secondsTime, "Intermediate");
                        frm_winning.Show();

                        pb_back.Enabled = false;
                        pnl_board.Enabled = false;
                    }

                    break;
                case 99:
                    for (int i = 0; i < 16; i++)
                    {
                        for (int j = 0; j < 30; j++)
                        {
                            if (BoardValues[i, j] == 0)
                            {
                                countClosedSpace++;
                            }
                        }
                    }

                    if (countClosedSpace == 0)
                    {
                        gameTimer.Stop();
                        showBombs(numBombs);
                        sound_player = new SoundPlayer("win.wav");
                        sound_player.Play();

                        WinningForm frm_winning = new WinningForm(frm_menu, this, secondsTime, "Expert");
                        frm_winning.Show();

                        pb_back.Enabled = false;
                        pnl_board.Enabled = false;
                    }

                    break;
                default:
                    break;
            }
        }

        // Função para mostrar bombas do campo de jogo
        private void showBombs(int numBombs)
        {
            switch (numBombs)
            {
                case 10:
                    // Precorre todos os botões 
                    for (int i = 0; i < 9; i++)
                    {
                        for (int j = 0; j < 9; j++)
                        {
                            // Onde é bomba coloca a imagem e cor de fundo
                            if (BoardValues[i, j] == 1)
                            {
                                BoardButtonList[i, j].BackgroundImage = Properties.Resources.bomb;
                                BoardButtonList[i, j].BackColor = Color.DarkRed;
                            }
                        }
                    }

                    break;
                case 40:
                    for (int i = 0; i < 16; i++)
                    {
                        for (int j = 0; j < 16; j++)
                        {
                            if (BoardValues[i, j] == 1)
                            {
                                BoardButtonList[i, j].BackgroundImage = Properties.Resources.bomb;
                                BoardButtonList[i, j].BackColor = Color.DarkRed;
                            }
                        }
                    }

                    break;
                case 99:
                    for (int i = 0; i < 16; i++)
                    {
                        for (int j = 0; j < 30; j++)
                        {
                            if (BoardValues[i, j] == 1)
                            {
                                BoardButtonList[i, j].BackgroundImage = Properties.Resources.bomb;
                                BoardButtonList[i, j].BackColor = Color.DarkRed;
                            }
                        }
                    }

                    break;
                default:
                    break;
            }
        }

        // Função para atualizar o tempo de jogo
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            secondsTime++;
            lbl_timer.Text = secondsTime.ToString();
        }

        // Voltar ao Menu
        private void pb_back_Click(object sender, EventArgs e)
        {
            this.Close();

            frm_menu.Show();
        }

        // Função para vencer o jogo - Esta função foi criada especificamente para testes e para a apresentação // Eliminar quando for para produção
        private void btn_win_Click(object sender, EventArgs e)
        {
            switch (numBombs)
            {
                case 10:
                    for (int i = 0; i < 9; i++)
                    {
                        for (int j = 0; j < 9; j++)
                        {
                            if (BoardValues[i, j] != 1)
                            {
                                BoardValues[i, j] = 2;
                                if (BoardButtonList[i, j].BackColor == Color.DarkGreen)
                                {
                                    BoardButtonList[i, j].BackColor = Color.FromArgb(148, 124, 103);
                                }
                                else
                                {
                                    BoardButtonList[i, j].BackColor = Color.FromArgb(194, 160, 129);
                                }
                                validateAdjacentPositions(BoardButtonList[i, j]);
                            }
                        }
                    }

                    break;
                case 40:
                    for (int i = 0; i < 16; i++)
                    {
                        for (int j = 0; j < 16; j++)
                        {
                            if (BoardValues[i, j] != 1)
                            {
                                BoardValues[i, j] = 2;
                                if (BoardButtonList[i, j].BackColor == Color.DarkGreen)
                                {
                                    BoardButtonList[i, j].BackColor = Color.FromArgb(148, 124, 103);
                                }
                                else
                                {
                                    BoardButtonList[i, j].BackColor = Color.FromArgb(194, 160, 129);
                                }
                                validateAdjacentPositions(BoardButtonList[i, j]);
                            }
                        }
                    }

                    break;
                case 99:
                    for (int i = 0; i < 16; i++)
                    {
                        for (int j = 0; j < 30; j++)
                        {
                            if (BoardValues[i, j] != 1)
                            {
                                BoardValues[i, j] = 2;
                                if (BoardButtonList[i, j].BackColor == Color.DarkGreen)
                                {
                                    BoardButtonList[i, j].BackColor = Color.FromArgb(148, 124, 103);
                                }
                                else
                                {
                                    BoardButtonList[i, j].BackColor = Color.FromArgb(194, 160, 129);
                                }
                                validateAdjacentPositions(BoardButtonList[i, j]);
                            }
                        }
                    }

                    break;
                default:
                    break;
            }

            checkGameWinner(numBombs);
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
