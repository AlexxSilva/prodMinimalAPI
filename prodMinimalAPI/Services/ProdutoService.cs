using prodMinimalAPI.Models;
using prodMinimalAPI.Repository;

namespace prodMinimalAPI.Services
{
    public class ProdutoService
    {
        private  readonly ProdutoRepository _produtoRepository;

        public ProdutoService(ProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public List<Produto> ObterTodos()
        {
            return _produtoRepository.ObterTodos();
        }
   
        public Produto? ObterPorId(int id)
        {
            return _produtoRepository.ObterPorId(id);
        }
    }
}
