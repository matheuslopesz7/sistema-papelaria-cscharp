namespace SistemaPapelaria.Model
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal PrecoVenda { get; set; }
        public int EstoqueAtual { get; set; }
        public int EstoqueMinimo { get; set; }
        public int IdCategoria { get; set; }
        public string NomeCategoria { get; set; }
    }
}