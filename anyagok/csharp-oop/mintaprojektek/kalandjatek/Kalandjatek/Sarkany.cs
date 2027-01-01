namespace Kalandjatek
{
    internal class Sarkany : Ellenfel
    {
        private const int TuzKor = 3;

        public Sarkany() : base("sárkány", 34, 5)
        {
        }

        protected override int Csapas()                  // minden harmadik támadása tűz
        {
            return Kor % TuzKor == 0 ? Ero * 3 : Ero;
        }

        public override string Leir()
        {
            return base.Leir() + (El && Kor % TuzKor == TuzKor - 1 ? ", mélyet lélegzik" : "");
        }
    }
}
