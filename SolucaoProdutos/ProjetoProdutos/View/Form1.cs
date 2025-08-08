namespace ProjetoProdutos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cadastarProdutoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmFilho frmFilho = new FrmFilho();
            frmFilho.MdiParent = this;
            frmFilho.Show();
        }
    }
}
