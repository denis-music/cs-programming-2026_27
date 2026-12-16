using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    public class PredmetServis
    {
        public void Add(Predmet predmet)
        {
            predmet.Id = GetPosljednjiId() + 1;
            InMemoryDb.predmeti.Add(predmet);
        }
        public int GetPosljednjiId()
        {
            return InMemoryDb.predmeti.Max(p => p.Id);
        }
        public List<Predmet> GetAll()
        {
            return InMemoryDb.predmeti;
        }
    }


}
