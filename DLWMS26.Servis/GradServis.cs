using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    public class GradServis
    {
        public void Add(Grad grad)
        {
            grad.Id = GetPosljednjiId() + 1;
            InMemoryDb.gradovi.Add(grad);
        }
        public List<Grad> GetByDrzavaId(int drzavaId)//1
        {
            return InMemoryDb.gradovi.Where(g => g.DrzavaId == drzavaId).ToList();
        }

        public int GetPosljednjiId()
        {
            return InMemoryDb.gradovi.Max(s => s.Id);
        }

        public List<Grad> GetAll()
        {
            return InMemoryDb.gradovi;
        }
        public Grad? GetById(int id)
        {
            return InMemoryDb.gradovi.Find(d => d.Id == id);
        }
    }
}
