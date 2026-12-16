using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    public class DrzavaServis
    {      

        public void Add(Drzava drzava)
        {
            drzava.Id = GetPosljednjiId() + 1;
            InMemoryDb.drzave.Add(drzava);
        }

        public int GetPosljednjiId()
        {
            return InMemoryDb.drzave.Max(s => s.Id);
        }

        public List<Drzava> GetAll()
        {
            return InMemoryDb.drzave;
        }
        public Drzava? GetById(int id)
        {
            return InMemoryDb.drzave.Find(d => d.Id == id);
        }
    }
}
