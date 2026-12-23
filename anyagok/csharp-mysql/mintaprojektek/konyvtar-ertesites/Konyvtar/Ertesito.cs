using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Konyvtar
{
    // Közös ős minden olyan osztálynak, amelyik szólni tud, ha egy tulajdonsága megváltozik
    public abstract class Ertesito : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // A nev paramétert nem kell megadni: a fordító a hívó tulajdonság nevét írja be
        protected void Valtozott([CallerMemberName] string? nev = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nev));
        }

        // Beállítja a mezőt, és szól, de csak ha az érték tényleg más. Igaz: volt változás.
        protected bool Beallit<T>(ref T mezo, T ertek, [CallerMemberName] string? nev = null)
        {
            if (EqualityComparer<T>.Default.Equals(mezo, ertek))
            {
                return false;
            }
            mezo = ertek;
            Valtozott(nev);
            return true;
        }
    }
}
