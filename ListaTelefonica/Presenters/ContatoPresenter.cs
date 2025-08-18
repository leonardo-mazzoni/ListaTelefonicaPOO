using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ListaTelefonica.Models;

namespace ListaTelefonica.Presenters
{
    public class ContatoPresenter
    {
        private Contexto db; 

        public ContatoPresenter()
        {
            db = new Contexto();
            db.Database.EnsureCreated(); 
        }
        public bool AdicionarContato(Contato contato)
        {
            db.Contatos.Add(contato);
            return db.SaveChanges() > 0; 
        }
        public List<Contato> FiltrarContatos(string busca = "")
        {
            busca = busca.ToLower(); 
            if (busca == "")
                return db.Contatos.ToList();
            return 
                db.Contatos.Where(c => c.Nome.ToLower().Contains(busca) || c.Telefone.ToLower().Contains(busca)).ToList();  
        }
        public Contato ObterContato( int id)
        {
            return db.Contatos.Find(id); 
        }
        public bool EditarContato (Contato contato)
        {
            db.Contatos.Update(contato);    
            return db.SaveChanges() > 0;
        }

        public bool RemoverContato( Contato contato)
        {
            db.Contatos.Remove(contato);
            return db.SaveChanges() > 0; 
        }
    }
}
