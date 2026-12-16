using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    public class SpolServis
    {    

        public void Add(Spol spol)
        {
            spol.Id = GetPosljednjiId() + 1;
            InMemoryDb.spolovi.Add(spol);
        }

        public int GetPosljednjiId()
        {
            return InMemoryDb.spolovi.Max(s => s.Id);
        }

        public List<Spol> GetAll()
        {
            return InMemoryDb.spolovi;
        }
        public Spol? GetById(int id)
        {
            return InMemoryDb.spolovi.Find(d => d.Id == id);
        }
    }
}
