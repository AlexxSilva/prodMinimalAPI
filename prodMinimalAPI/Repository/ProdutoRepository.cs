using prodMinimalAPI.Models;

namespace prodMinimalAPI.Repository
{
    public class ProdutoRepository
    {

        private readonly List<Produto> produtos = new List<Produto>
            {
                new Produto(1,"Produto1", 10.0m),
                new Produto(2,"Produto2", 20.0m),
                new Produto(3,"Produto3", 30.0m),
            };

        public List<Produto> ObterTodos()
        {
            return produtos;
        }

        public Produto? ObterPorId(int id)
        {
            return produtos.FirstOrDefault(x => x.Id == id);
        }
    }
}
