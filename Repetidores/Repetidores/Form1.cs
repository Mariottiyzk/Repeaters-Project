namespace Repetidores
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnWhile_Click(object sender, EventArgs e)
        {
            int numero = 0;

            LstMostra.Items.Clear(); // Limpa a caixa antes //

            while (numero <= 100)
            {
                if (numero % 2 != 0)  // != significa que é diferente de 0 //
                {

                    LstMostra.Items.Add(numero); // Aparece os numeros //
                }
                numero++; // Numero recebe numero + 1 //
            }
        }

        private void BtnDoWhile_Click(object sender, EventArgs e)
        {
            int number = 0;

            LstMostra.Items.Clear();

            do
            {
                LstMostra.Items.Add(number);
                number += 5; // Pega o numero e adiciona 5 //
            } while (number <= 100);
        }

        private void BtnFor_Click(object sender, EventArgs e)
        {
            int num1 = 0, num2 = 0, proxn = 0;

            for (int i = 0; i < 10; i ++)
            {
                LstMostra.Items.Add(proxn);
                proxn = num1 + num2;
                num1 = num2;
                num2 = proxn;
            }
        }
    }
}
