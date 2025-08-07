using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E24_JokenPo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTesoura_Click(object sender, EventArgs e)
        {

        }

        private void btnPedra_Click(object sender, EventArgs e)
        {

        }

        private void btnPapel_Click(object sender, EventArgs e)
        {

        }

        private void startgame(int opcao)
        {
            game jogo = new game();

            switch (jogo.Jogar(opcao))
            {

                case game.Resultado.ganhar:
                    pictureResultado.BackgroundImage = Image.FromFile("imagens/Ganhar.png");
                    goto default;
                case game.Resultado.perder:
                    pictureResultado.BackgroundImage = Image.FromFile("imagens/Perder.png");
                    goto default;
                case game.Resultado.empatar:
                    pictureResultado.BackgroundImage = Image.FromFile("imagens/Empatar.png");
                    goto default;
                default:
                    pictureVoce.BackgroundImage = jogo.ImgJogador;
                    picturePC.BackgroundImage = jogo.ImgPC;
                    break;
            }

        }


    }
}
