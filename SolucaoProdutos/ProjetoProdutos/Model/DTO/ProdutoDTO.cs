using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoProdutos.Model.DTO
{
    internal class ProdutoDTO
    {
        private int idProduto;
        private string nome;
        private decimal quantidade;
        private double preco;
        private string categoria;
        private string status;
        private string promocao;

        public ProdutoDTO()
        {

        }

        public ProdutoDTO(int idProduto, string nome, decimal quantidade, double preco, string categoria, string status, string promocao)
        {
            this.idProduto = idProduto;
            this.nome = nome;
            this.quantidade = quantidade;
            this.preco = preco;
            this.categoria = categoria;
            this.status = status;
            this.promocao = promocao;
        }

        public ProdutoDTO(string nome, decimal quantidade, double preco, string categoria, string status, string promocao)
        {
            this.nome = nome;
            this.quantidade = quantidade;
            this.preco = preco;
            this.categoria = categoria;
            this.status = status;
            this.promocao = promocao;
        }

        public int IdProduto { get => idProduto; set => idProduto = value; }

        public string Nome { get => nome; set => nome = value; }

        public decimal Quantidade { get => quantidade; set => quantidade = value; }

        public double Preco { get => preco; set => preco = value; }

        public string Categoria { get => categoria; set => categoria = value; }

        public string Status { get => status; set => status = value; }

        public string Promocao { get => promocao; set => promocao = value; }
    }
}
