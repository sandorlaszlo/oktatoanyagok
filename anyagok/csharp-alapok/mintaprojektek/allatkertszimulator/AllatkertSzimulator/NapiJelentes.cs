namespace AllatkertSzimulator
{
    internal class NapiJelentes
    {
        public int Nap { get; }
        public Idojaras Idojaras { get; }
        public int Latogatok { get; set; }
        public int Bevetel { get; set; }
        public int Kiadas { get; set; }
        public List<string> Esemenyek { get; } = new List<string>();

        public NapiJelentes(int nap, Idojaras idojaras)
        {
            Nap = nap;
            Idojaras = idojaras;
        }
    }
}
