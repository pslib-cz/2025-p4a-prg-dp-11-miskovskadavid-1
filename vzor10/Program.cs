using System;

namespace KavovarStatePattern
{
    // Rozhraní pro stav kávovaru
    public interface IKavovarState
    {
        void StiskTlacitka(Kavovar context);
    }

    // Stav: Čekání na akci
    public class CekaniState : IKavovarState
    {
        public void StiskTlacitka(Kavovar context)
        {
            Console.WriteLine("Zobrazuji nabídku nápojů...");
            // Přechod do stavu mletí (pro ukázku)
            context.ZmenStav(new MletiState());
        }
    }

    // Stav: Mletí kávy
    public class MletiState : IKavovarState
    {
        public void StiskTlacitka(Kavovar context)
        {
            Console.WriteLine("Mletí zrušeno.");
            // Přechod zpět do čekání
            context.ZmenStav(new CekaniState());
        }
    }

    // Stav: Nalévání horké vody
    public class NalivaniVodyState : IKavovarState
    {
        public void StiskTlacitka(Kavovar context)
        {
            Console.WriteLine("Tlačítko je nyní neaktivní z bezpečnostních důvodů.");
            // Zůstává ve stejném stavu
        }
    }

    // Kontext: Kávovar
    public class Kavovar
    {
        private IKavovarState _stav;

        public Kavovar()
        {
            _stav = new CekaniState();
        }

        public void ZmenStav(IKavovarState novyStav)
        {
            _stav = novyStav;
        }

        public void StiskTlacitka()
        {
            _stav.StiskTlacitka(this);
        }
    }

    class Program
    {
        static void Main()
        {
            var kavovar = new Kavovar();

            kavovar.StiskTlacitka(); // Čekání -> nabídka nápojů -> mletí
            kavovar.StiskTlacitka(); // Mletí -> zrušení -> čekání

            kavovar.ZmenStav(new NalivaniVodyState());
            kavovar.StiskTlacitka(); // Nalévání vody -> tlačítko neaktivní
        }
    }
}
