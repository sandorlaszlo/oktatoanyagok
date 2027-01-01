namespace Kalandjatek
{
    internal class Gyogyital : Targy, IHasznalhato
    {
        private const int Pont = 12;

        public bool Elfogy => true;

        public Gyogyital() : base("gyógyital", 1)
        {
        }

        public string Hasznal(Hos hos)
        {
            hos.Gyogyul(Pont);
            return $"Jólesik. Életerőd: {hos.Eletero}/{hos.MaxEletero}";
        }
    }
}
