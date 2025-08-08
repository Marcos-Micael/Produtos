using MySqlConnector;
using ProjetoProdutos.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoProdutos.Model.DAO
{
    internal class ProdutoDAO
    {
        private MySqlConnection con;
        private string comandoSql = "";
        private MySqlCommand envelope;
        private MySqlDataReader cursor;
        private List<ProdutoDTO> listadeprodutos;
        public ProdutoDAO()
        {
            string strconexao = "server=localhost;userid=root;password=;database=produtos";
            con = new MySqlConnection(strconexao);
        }

        public bool Salvar(ProdutoDTO produtodto)
        {
            con.Open();
            comandoSql = "INSERT INTO produto (nome, preco, categoria, quantidade, promocao, status) values (@nome, @preco, @categoria, @quantidade, @promocao, @status)";
            envelope = new MySqlCommand();
            envelope.CommandText = comandoSql;
            envelope.Connection = con;

            envelope.Parameters.AddWithValue("@nome", produtodto.Nome);
            envelope.Parameters.AddWithValue("@preco", produtodto.Preco);
            envelope.Parameters.AddWithValue("@categoria", produtodto.Categoria);
            envelope.Parameters.AddWithValue("@quantidade", produtodto.Quantidade);
            envelope.Parameters.AddWithValue("@promocao", produtodto.Promocao);
            envelope.Parameters.AddWithValue("@status", produtodto.Status);
            envelope.Prepare();
            int resultado = envelope.ExecuteNonQuery();
            con.Close();

            if (resultado > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public List<ProdutoDTO> Listar()
        {
            listadeprodutos = new List<ProdutoDTO>();
            con.Open();
            comandoSql = "Select * from Produto";

            envelope = new MySqlCommand(comandoSql,con);
            envelope.Prepare();
            cursor = envelope.ExecuteReader();
            
            while (cursor.Read())
            {
                ProdutoDTO produtoDTO = new ProdutoDTO();

                produtoDTO.IdProduto = cursor.GetInt32("idProduto");
                produtoDTO.Nome = cursor.GetString("nome");
                produtoDTO.Preco = cursor.GetDouble("preco");
                produtoDTO.Quantidade = cursor.GetDecimal("quantidade");
                produtoDTO.Promocao = cursor.GetString("promocao");
                produtoDTO.Status = cursor.GetString("status");
                produtoDTO.Categoria = cursor.GetString("categoria");
                listadeprodutos.Add(produtoDTO);
            }

            return listadeprodutos;
        }

        public bool Atualizar(ProdutoDTO produtoDTO)
        {
            con.Open();
            comandoSql = "UPDATE produto SET nome = @nome, categoria = @categoria, status = @status, " +
                "preco = @preco, promocao = @promocao, quantidade = @quantidade WHERE idProduto = @idproduto;";

            envelope = new MySqlCommand();
            envelope.CommandText = comandoSql;
            envelope.Connection = con;

            envelope.Parameters.AddWithValue("@nome", produtoDTO.Nome);
            envelope.Parameters.AddWithValue("@categoria", produtoDTO.Categoria);
            envelope.Parameters.AddWithValue("@status", produtoDTO.Status);
            envelope.Parameters.AddWithValue("@preco", produtoDTO.Preco);
            envelope.Parameters.AddWithValue("@promocao", produtoDTO.Promocao);
            envelope.Parameters.AddWithValue("@quantidade", produtoDTO.Quantidade);
            envelope.Parameters.AddWithValue("@idproduto", produtoDTO.IdProduto);
            envelope.Prepare();
            int resultado = envelope.ExecuteNonQuery();
            con.Close();
            if (resultado > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Excluir(int idProduto)
        {
            con.Open();
            comandoSql = "DELETE FROM produto WHERE idProduto = @idproduto;";
            envelope = new MySqlCommand();
            envelope.CommandText = comandoSql;
            envelope.Connection = con;
            envelope.Parameters.AddWithValue("@idproduto", idProduto);
            envelope.Prepare();
            int resultado = envelope.ExecuteNonQuery();
            con.Close();
            if (resultado > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
