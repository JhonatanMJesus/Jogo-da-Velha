namespace AppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        int movimentos = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private string CheckWin()
        {
            string[,] tab = {
                { btn10.Text, btn11.Text, btn12.Text },
                { btn20.Text, btn21.Text, btn22.Text },
                { btn30.Text, btn31.Text, btn32.Text }
            };

            //Verificação das Linhas/colunas
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(tab[i, 0]) && tab[i, 0] == tab[i, 1] && tab[i, 1] == tab[i, 2])
                    return tab[i, 0];

                if (!string.IsNullOrEmpty(tab[0, i]) && tab[0, i] == tab[1, i] && tab[1, i] == tab[2, i])
                    return tab[0, i];
            }

            // Verificação das Diagonais
            if (!string.IsNullOrEmpty(tab[0, 0]) && tab[0, 0] == tab[1, 1] && tab[1, 1] == tab[2, 2])
                return tab[0, 0];

            if (!string.IsNullOrEmpty(tab[0, 2]) && tab[0, 2] == tab[1, 1] && tab[1, 1] == tab[2, 0])
                return tab[0, 2];

            return null;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button clicado = (Button)sender;

            if (!string.IsNullOrEmpty(clicado.Text)) return;

            clicado.Text = vez;
            movimentos++;

            string vencedor = CheckWin();

            if(vencedor != null)
            {
                await DisplayAlertAsync("Fim de Jogo!", $"Jogador {vencedor} venceu!", "Ok");
            }
            else if (movimentos == 9)
            {
                await DisplayAlertAsync("Fim de Jogo!", "Empate", "Ok");
            }
            else
            {
                vez = (vez == "X") ? "O" : "X";
            }
        }
    }
}
