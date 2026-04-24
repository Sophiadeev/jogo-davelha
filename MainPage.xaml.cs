using System;
using Microsoft.Maui.Controls;

namespace AppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        Button[] botoes;

        /*
        Pseudocódigo detalhado (plano de correção):
        1. Problema: A chamada atual usa a sintaxe genérica `FindByName<Button>("bX")`, mas a API disponível expõe apenas `FindByName(string)`.
        2. Solução: Chamar `FindByName("bX")` e converter o resultado para `Button` usando `as Button` ou `(Button)`.
           - Usar operador `as Button` seguido de coalescência nula para lançar `InvalidOperationException` caso o controle não exista ou não seja um Button.
           - Isso evita o erro de compilação CS0308 e fornece uma mensagem de erro clara em tempo de execução.
        3. Implementação:
           - Manter `InitializeComponent()`.
           - Inicializar `botoes` com 9 entradas, cada uma obtida por `FindByName("bX") as Button ?? throw ...`.
        4. Garantias:
           - Não alterar lógica de jogo existente.
           - Se o nome no XAML estiver errado ou o tipo não for `Button`, a exceção indicará exatamente qual controle está faltando.
        5. Observações:
           - Não são necessárias alterações adicionais em outras partes do arquivo para resolver CS0308.
        */

        public MainPage()
        {
            InitializeComponent();

            botoes = new Button[]
            {
                FindByName("b0") as Button ?? throw new InvalidOperationException("Controle 'b0' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b1") as Button ?? throw new InvalidOperationException("Controle 'b1' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b2") as Button ?? throw new InvalidOperationException("Controle 'b2' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b3") as Button ?? throw new InvalidOperationException("Controle 'b3' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b4") as Button ?? throw new InvalidOperationException("Controle 'b4' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b5") as Button ?? throw new InvalidOperationException("Controle 'b5' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b6") as Button ?? throw new InvalidOperationException("Controle 'b6' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b7") as Button ?? throw new InvalidOperationException("Controle 'b7' não encontrado ou não é um Button. Verifique o XAML e o x:Name."),
                FindByName("b8") as Button ?? throw new InvalidOperationException("Controle 'b8' não encontrado ou não é um Button. Verifique o XAML e o x:Name.")
            };
        }

        private async void Button_Clicked(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            // Não permite clicar duas vezes
            if (!string.IsNullOrEmpty(btn.Text)) return;

            // Jogador
            btn.Text = "X";

            if (VerificarVencedor("X"))
            {
                await DisplayAlertAsync("Fim de jogo", "X venceu!", "OK");
                ResetarJogo();
                return;
            }

            if (VerificarEmpate())
            {
                await DisplayAlertAsync("Fim de jogo", "Deu velha!", "OK");
                ResetarJogo();
                return;
            }

            // IA joga
            JogadaIA();

            if (VerificarVencedor("O"))
            {
                await DisplayAlertAsync("Fim de jogo", "O venceu!", "OK");
                ResetarJogo();
                return;
            }

            if (VerificarEmpate())
            {
                await DisplayAlertAsync("Fim de jogo", "Deu velha!", "OK");
                ResetarJogo();
                return;
            }
        }

        // ✔ Verifica vitória
        bool VerificarVencedor(string jogador)
        {
            int[,] c = {
                {0,1,2}, {3,4,5}, {6,7,8},
                {0,3,6}, {1,4,7}, {2,5,8},
                {0,4,8}, {2,4,6}
            };

            for (int i = 0; i < c.GetLength(0); i++)
            {
                if (botoes[c[i, 0]].Text == jogador &&
                    botoes[c[i, 1]].Text == jogador &&
                    botoes[c[i, 2]].Text == jogador)
                    return true;
            }

            return false;
        }

        // ✔ Verifica empate
        bool VerificarEmpate()
        {
            foreach (var b in botoes)
            {
                if (string.IsNullOrEmpty(b.Text))
                    return false;
            }
            return true;
        }

        // ✔ IA simples
        void JogadaIA()
        {
            Random rnd = new Random();

            while (true)
            {
                int i = rnd.Next(0, 9);

                if (string.IsNullOrEmpty(botoes[i].Text))
                {
                    botoes[i].Text = "O";
                    break;
                }
            }
        }

        // ✔ Reset
        void ResetarJogo()
        {
            foreach (var b in botoes)
                b.Text = "";
        }

        // Helper para compatibilidade com chamadas existentes de DisplayAlertAsync (se não existir, usa DisplayAlert)
        async System.Threading.Tasks.Task DisplayAlertAsync(string title, string message, string cancel)
        {
            await DisplayAlert(title, message, cancel);
        }
    }
}
