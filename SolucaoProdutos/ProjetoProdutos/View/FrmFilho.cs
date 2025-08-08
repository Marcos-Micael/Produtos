using ProjetoProdutos.Controller;
using ProjetoProdutos.Model.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoProdutos
{
    public partial class FrmFilho : Form
    {
        public FrmFilho()
        {
            InitializeComponent();
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {

        }

        private void BtnSalvar_Click_1(object sender, EventArgs e)
        {
            string nome = "", categoria = "", status = "", promocao = "", strPreco = "";
            decimal quantidade = 0;
            double preco = 0;
            bool resultadosalvar = true;
            String strIdProduto = "";

            strIdProduto = TxtIdProduto.Text;
            nome = TxtNome.Text;
            categoria = CmbCategoria.Text;
            quantidade = NudQuantidade.Value;
            strPreco = TxtPreco.Text;
            preco = Double.Parse(strPreco);

            if (RdbSim.Checked == true)
            {
                promocao = "Sim";
            }
            else
            {
                promocao = "Não";
            }

            if ((ChkPacote.Checked == true) && (ChkUnitario.Checked == true))
            {
                status = "Pacote e Unitário";
            }
            else if (ChkPacote.Checked == true)
            {
                status = "Pacote";
            }
            else
            {
                status = "Unitário";
            }



            ProdutoController produtoController = new ProdutoController();
            if(strIdProduto == "")
            {
                resultadosalvar = produtoController.SalvarProduto(nome, quantidade, preco, categoria, status, promocao);
            }
            else
            {
                int idProduto = Convert.ToInt32(strIdProduto);
                resultadosalvar = produtoController.atualizarProduto(idProduto, nome, categoria, quantidade, preco, status, promocao);
            }
            if (resultadosalvar == true)
            {
                MessageBox.Show("Produto salvo com sucesso.");
            }
            else
            {
                MessageBox.Show("Erro ao salvar o produto.");
            }

        }

        private void BtnListar_Click(object sender, EventArgs e)
        {
            string[] dados = new string[7];

            DgvProdutos.AutoGenerateColumns = false;
            DgvProdutos.Rows.Clear();

            ProdutoController produtoController = new ProdutoController();

            List<ProdutoDTO> listadeprodutos = produtoController.ListarProdutos();

            foreach (ProdutoDTO produtoDTO in listadeprodutos)
            {
                dados[0] = produtoDTO.IdProduto.ToString();
                dados[1] = produtoDTO.Nome.ToString();
                dados[2] = produtoDTO.Categoria.ToString();
                dados[3] = produtoDTO.Quantidade.ToString();
                dados[4] = produtoDTO.Preco.ToString();
                dados[5] = produtoDTO.Status.ToString();
                dados[6] = produtoDTO.Promocao.ToString();

                DgvProdutos.Rows.Add(dados);
            }
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            string stridProduto = "";
            int idProduto = 0;
            bool resultadodaselecao = false;

            stridProduto = TxtIdProduto.Text;

            if (stridProduto == "")
            {
                MessageBox.Show("Informe o ID do produto a ser excluído.");
                return;
            }
            else
            {
                idProduto = Convert.ToInt32(stridProduto);
                ProdutoController produtoController = new ProdutoController();
                resultadodaselecao = produtoController.excluirProduto(idProduto);
                if (resultadodaselecao)
                {
                    MessageBox.Show("Produto excluído com sucesso.");
                }
                else
                {
                    MessageBox.Show("Erro ao excluir o produto.");
                }
                LimparCampos();
            }

        }

        public void LimparCampos()
        {
            TxtIdProduto.Text = "";
            TxtNome.Text = "";
            NudQuantidade.Value = 0;
            TxtPreco.Text = "";
            CmbCategoria.Text = "";
            RdbSim.Checked = false;
            RdbNao.Checked = false;
            ChkPacote.Checked = false;
            TxtNome.Focus();
        }

        private void DgvProdutos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string idProduto = "", nome = "", categoria = "", status = "", promocao = "";
            decimal quantidade = 0;
            double preco = 0;

            idProduto = DgvProdutos.Rows[e.RowIndex].Cells[0].Value.ToString();
            nome = DgvProdutos.Rows[e.RowIndex].Cells[1].Value.ToString();
            categoria = DgvProdutos.Rows[e.RowIndex].Cells[2].Value.ToString();
            quantidade = Convert.ToDecimal(DgvProdutos.Rows[e.RowIndex].Cells[3].Value);
            preco = Convert.ToDouble(DgvProdutos.Rows[e.RowIndex].Cells[4].Value);
            status = DgvProdutos.Rows[e.RowIndex].Cells[5].Value.ToString();
            promocao = DgvProdutos.Rows[e.RowIndex].Cells[6].Value.ToString();

            TxtIdProduto.Text = idProduto;
            TxtNome.Text = nome;
            NudQuantidade.Value = quantidade;
            TxtPreco.Text = Convert.ToString(preco);

            switch (categoria)
            {
                case "Higiene Pessoal":
                    CmbCategoria.SelectedIndex = 0;
                break;
                
                case "Doce":
                    CmbCategoria.SelectedIndex = 1;
                break;
                
                case "Limpeza":
                    CmbCategoria.SelectedIndex = 2;
                break;
                
                case "Frios":
                    CmbCategoria.SelectedIndex = 3;
                    break;

                case "Lacticinios":
                    CmbCategoria.SelectedIndex = 4;
                    break;
                
                case "Hortifruti":
                    CmbCategoria.SelectedIndex = 5;
                    break;

                case "Bebidas":
                    CmbCategoria.SelectedIndex = 6;
                    break;

                case "Padaria":
                    CmbCategoria.SelectedIndex = 7;
                    break;

                case "Farmacia":
                    CmbCategoria.SelectedIndex = 8;
                    break;

                case "Artigos para o lar":
                    CmbCategoria.SelectedIndex = 9;
                    break;

            }

            if(status == "Pacote")
            {
                ChkPacote.Checked = true;
            }
            else
            {
                ChkUnitario.Checked = true;
            }

            if (promocao == "Sim")
            {
                RdbSim.Checked = true;
            }
            else
            {
                RdbNao.Checked = true;
            }
        }
    }
}
