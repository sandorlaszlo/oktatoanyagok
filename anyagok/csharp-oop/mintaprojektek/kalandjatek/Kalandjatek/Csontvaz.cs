namespace Kalandjatek
{
    internal class Csontvaz : Ellenfel
    {
        private bool _osszeallt;

        public Csontvaz() : base("csontváz", 14, 4)
        {
        }

        protected override int Csapas()
        {
            return Ero;
        }

        public override void Serul(int pont)             // elsőre még nem adja fel
        {
            base.Serul(pont);
            if (!El && !_osszeallt)
            {
                _osszeallt = true;
                Gyogyul(6);
            }
        }

        public override string Leir()
        {
            return base.Leir() + (El && _osszeallt ? ", a csontjai újra összeálltak" : "");
        }
    }
}
