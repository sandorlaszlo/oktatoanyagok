namespace Kalandjatek
{
    internal abstract class Ellenfel : Leny
    {
        protected int Ero { get; }
        protected int Kor { get; private set; }          // hányszor támadott már

        public Ellenfel(string nev, int eletero, int ero) : base(nev, eletero)
        {
            Ero = ero;
        }

        public int Tamad()                               // sablon: a számlálás közös
        {
            Kor++;
            return Csapas();
        }

        protected abstract int Csapas();

        public virtual string Leir()
        {
            return $"{Nev} ({Eletero}/{MaxEletero} életerő)";
        }
    }
}
