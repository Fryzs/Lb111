using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lb111
{

    public class SeasonManager : ISubject
    {
        private readonly List<IObserver> observers = new List<IObserver>();
        private Season currentSeason;

        public void Attach(IObserver observer)
        {
            // Повторна підписка давала б подвійні сповіщення.
            if (!observers.Contains(observer))
                observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void SetSeason(Season season)
        {
            currentSeason = season;
            Notify();
        }

        public Season GetSeason()
        {
            return currentSeason;
        }

        public void Notify()
        {
            foreach (var observer in observers)
            {
                observer.Update(currentSeason);
            }
        }
    }
}
