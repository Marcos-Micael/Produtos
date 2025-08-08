using ProjetoProdutos.Model.DAO;
using ProjetoProdutos.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoProdutos.Controller
{
    internal class ProdutoController
    {
        public bool SalvarProduto(String nome, decimal quantidade, double preco, String categoria, string status, string promocao)
        {
            bool retornodao = false;
            ProdutoDTO produtoDTO = new ProdutoDTO(nome, quantidade, preco, categoria, status, promocao);
            ProdutoDAO produtoDAO = new ProdutoDAO();
            retornodao  = produtoDAO.Salvar(produtoDTO);
            return retornodao;
        }

        public List<ProdutoDTO> ListarProdutos()
        {
            ProdutoDAO produtoDAO= new ProdutoDAO();
            List<ProdutoDTO> listadeprodutos = produtoDAO.Listar();
            return listadeprodutos;
        }

        public bool atualizarProduto(int idProduto, string nome, string categoria, decimal quantidade, 
            double preco, string status, string promocao)
        {
            bool retornadao = false;
            ProdutoDTO produtoDTO = new ProdutoDTO(idProduto, nome, quantidade, preco, categoria, status, promocao);
            ProdutoDAO produtoDAO = new ProdutoDAO();
            retornadao = produtoDAO.Atualizar(produtoDTO);
            return retornadao;
        }

        public bool excluirProduto(int idProduto)
        {
            bool retornadao = false;
            ProdutoDAO produtoDAO = new ProdutoDAO();
            retornadao = produtoDAO.Excluir(idProduto);
            return retornadao;
        }
    }
}
