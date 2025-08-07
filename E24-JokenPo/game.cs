using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E24_JokenPo
{
    internal class game
    {
        public enum Resultado
        {
            ganhar, perder, empatar
        }

        //Vetor (array) para armanezar as imagens ----> caminho da imagem
        public static Image[] imagens =
        {

            Image.FromFile("imagens/Pedra.png"),
            Image.FromFile("imagens/Papel.png"),
            Image.FromFile("imagens/Tesoura.png"),

        };

        //Metodo para colocar as imagens do jogador e do pc
        public Image ImgPC { get; set; }
        public Image ImgJogador { get; set; }

        public Resultado Jogar(int jogador)
        {
            int PC = JogadaPC();

            ImgJogador = imagens[jogador]; //Salvar na variavel Imgjogador a imagem que o jogador escolheu
            ImgPC = imagens[PC];// Salvar na variavel ImgPC a imagem que o PC escolheu 

            if (jogador == PC)
            {
                return Resultado.empatar;
            }
            //Jogador = pedra e Pc = papel ou jogador = papel e pc = pedra ----> PC ganha 
            else if ((jogador == 0 && PC == 1) || (jogador == 1 && PC == 2) || (jogador == 2 && PC == 0))
            {

                return Resultado.perder;
            }
            else
            {
                return Resultado.ganhar;
            }
        }
            private int JogadaPC()
            {
            //variavel mil vai guardar o milissegundos
            int mil = DateTime.Now.Millisecond;

            if (mil < 333)
            {
                return 0;
            }
            else if (mil >= 33 & mil < 677)
            {
                return 1;
            }
            else
            {
                return 2;


            }


            }


        

    }
}
