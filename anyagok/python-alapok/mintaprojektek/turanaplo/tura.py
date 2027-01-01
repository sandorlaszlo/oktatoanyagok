class Tura:
    def __init__(self, sor):
        adatok = sor.strip().split(";")
        self.nev = adatok[0]
        self.tajegyseg = adatok[1]
        self.tav = float(adatok[2].replace(",", "."))
        self.szint = int(adatok[3])
        self.ido = adatok[4]
        self.nehezseg = adatok[5]
        ora, perc = self.ido.split(":")
        self.percek = int(ora) * 60 + int(perc)

    def sebesseg(self):
        """Átlagsebesség km/h-ban."""
        return self.tav / (self.percek / 60)
