using Microsoft.EntityFrameworkCore;
using NyvieDB.BdContext;
using NyvieDB.Interfaces;
using NyvieDB.Models;

namespace NyvieDB.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly NyvieContext _context;

        public TicketRepository(NyvieContext context)
        {
            _context = context;
        }


        public string AtualizarIdUrl(Guid idTicket, Ticket ticketAtualizado)
        {
            try
            {
                var ticketBuscado = _context.Tickets.Find(idTicket);

                if (ticketBuscado == null)
                {
                    return "Ticket não encontrado";
                }

                // Atualiza somente os campos informados
                if (ticketAtualizado.IdUsuario != null)
                    ticketBuscado.IdUsuario = ticketAtualizado.IdUsuario;

                if (ticketAtualizado.IdDepartamento != null)
                    ticketBuscado.IdDepartamento = ticketAtualizado.IdDepartamento;

                if (ticketAtualizado.IdCliente != null)
                    ticketBuscado.IdCliente = ticketAtualizado.IdCliente;

                if (ticketAtualizado.IdPrioridade != null)
                    ticketBuscado.IdPrioridade = ticketAtualizado.IdPrioridade;

                if (ticketAtualizado.IdStatusTicket != null)
                    ticketBuscado.IdStatusTicket = ticketAtualizado.IdStatusTicket;

                if (!string.IsNullOrWhiteSpace(ticketAtualizado.Nome))
                    ticketBuscado.Nome = ticketAtualizado.Nome;

                if (!string.IsNullOrWhiteSpace(ticketAtualizado.Descricao))
                    ticketBuscado.Descricao = ticketAtualizado.Descricao;

                _context.SaveChanges();

                return "Ticket atualizado com sucesso";
            }
            catch (Exception error)
            {
                var mensagem = error.InnerException?.Message ?? error.Message;

                Console.WriteLine("ERRO AO ATUALIZAR TICKET:"); 
                Console.WriteLine(error.ToString());

                return "Erro ao atualizar ticket: " + mensagem;
            }
        }


        public Ticket BuscarPorId(Guid idTicket)
        {
            try
            {
                return _context.Tickets
                    .Include(t => t.IdClienteNavigation)
                    .Include(t => t.IdDepartamentoNavigation)
                    .Include(t => t.IdPrioridadeNavigation)
                    .Include(t => t.IdUsuarioNavigation)
                    .Include(t => t.IdStatusTicketNavigation)
                    .FirstOrDefault(t => t.IdTicket == idTicket)!;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string Cadastrar(Ticket novoTicket)
        {
            try
            {
                var novoTicketCadastrado = new Ticket
                {
                    IdTicket = novoTicket.IdTicket,
                    Nome = novoTicket.Nome,
                    Descricao = novoTicket.Descricao,
                    Imagem = novoTicket.Imagem,
                    IdCliente = novoTicket.IdCliente,
                    IdUsuario = novoTicket.IdUsuario,
                    IdStatusTicket = novoTicket.IdStatusTicket,
                    IdDepartamento = novoTicket.IdDepartamento,
                    IdPrioridade = novoTicket.IdPrioridade
                };
                _context.Tickets.Add(novoTicketCadastrado);
                _context.SaveChanges();
                return "Ticket cadastrado com sucesso";
            }
            catch (Exception error)
            {
                return ("Erro ao cadastrar ticket" + error.Message);
            }
        }

        public string Deletar(Guid idTicket)
        {
            try
            {
                var ticketParaDeletar = _context.Tickets.Find(idTicket);
                if (ticketParaDeletar != null)
                {
                    _context.Tickets.Remove(ticketParaDeletar);
                    _context.SaveChanges();
                    return "Ticket deletado com sucesso";
                }
                else
                {
                    return "Ticket não encontrado";
                }
            }
            catch (Exception error)
            {
                return ("Erro ao deletar ticket " + error.Message);
            }
        }

        public List<Ticket> Listar()
        {
            return _context.Tickets
                .OrderBy(t => t.DataHora)
                .OrderBy(t => t.Nome)
                .Include(t => t.IdClienteNavigation)
                .Include(t => t.IdUsuarioNavigation)
                .Include(t => t.IdStatusTicketNavigation)
                .Include(t => t.IdDepartamentoNavigation)
                .Include(t => t.IdPrioridadeNavigation).ToList();
        }
    }
}
