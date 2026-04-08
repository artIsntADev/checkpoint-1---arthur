using UnityEngine;

public class MonstrosElementais : MonoBehaviour
{
    [SerializeField] int elementoPlayer;
    int elementoBot;
    int pontosPlayer = 0;
    int pontosBot = 0;

    // nome:Arthur Damin
    // rm:572064
    
    void Start()
    {
        print("1=fogo 2=água 3=pedra");
    }

    
    void Update()
    {
        elementoBot = Random.Range(1, 4);
       
        if (pontosPlayer < 3 & pontosBot < 3 && Input.anyKeyDown)
        {
            elementoBot = Random.Range(1, 4);

            if (elementoPlayer == 1 && elementoBot == 3)
            {
                print("Jogador escolheu fogo e a CPU escolheu pedra, 1 ponto para o jogador");
                pontosPlayer = pontosPlayer + 1;
            }
            else if (elementoBot == 1 && elementoPlayer == 3)
            {
                print("Jogador escolheu pedra e a CPU escolheu fogo, 1 ponto para a CPU");
                pontosBot = pontosBot + 1;
            }
            else if (elementoPlayer == 2 && elementoBot == 1)
            {
                print("Jogador escolheu água e a CPU escolheu fogo, 1 ponto para o jogador");
                pontosPlayer = pontosPlayer + 1;
            }
            else if (elementoBot == 2 && elementoPlayer == 1)
            {
                print("Jogador escolheu fogo e a CPU escolheu água, 1 ponto para a CPU");
                pontosBot = pontosBot + 1;
            }
            else if (elementoPlayer == 3 && elementoBot == 2)
            {
                print("Jogador escolheu pedra e a CPU escolheu fogo, 1 ponto para o jogador");
                pontosPlayer = pontosPlayer + 1;
            }
            else if (elementoBot == 3 && elementoPlayer == 2)
            {
                print("Jogador escolheu água e a CPU escolheu pedra, 1 ponto para a CPU");
                pontosBot = pontosBot + 1;
            }
            else if (pontosPlayer == pontosBot)
            {
                print("O jogador e CPU escolheram o mesmo elemento");
                print("empate");
            }
            else
            {

            }
             
            print("O jogador tem " + pontosPlayer + " Pontos e a CPU tem " + pontosBot + " Pontos.");
        }
        else if (pontosPlayer == 3 | pontosBot == 3)
        {
            print("FIM DE JOGO");

            if (pontosPlayer == 3)
            {
                print("Jogador ganhou");
                pontosPlayer = pontosPlayer + 1;
            }
            else if (pontosBot == 3)
            {
                print("CPU ganhou");
                pontosBot = pontosBot + 1;
            }

        }


    }
}
