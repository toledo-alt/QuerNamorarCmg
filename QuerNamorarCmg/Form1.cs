namespace QuerNamorarCmg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random random = new Random();

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Eu sabia que você iria dizer sim para o goat!");
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            

            int maxX = this.ClientSize.Width - button1.Width;
            int maxY = this.ClientSize.Height - button1.Height;


            int newX = random.Next(0, Math.Max(1, maxX));
            int newY = random.Next(0, Math.Max(1, maxY));


            button1.Location = new Point(newX, newY);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Você clicou no botão 'Não', mas não tem como escapar do meu charme! 😎"); 
        }
    }
}
