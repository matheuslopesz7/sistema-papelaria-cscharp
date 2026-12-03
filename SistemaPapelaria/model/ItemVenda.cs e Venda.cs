using System;
using System.Collections.Generic;

namespace SistemaPapelaria.Model
{
    public class ItemVenda
    {
        public int IdItemVenda { get; set; }
        public int IdVenda { get; set; }
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class Venda
    {
        public int IdVenda { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
    }
}