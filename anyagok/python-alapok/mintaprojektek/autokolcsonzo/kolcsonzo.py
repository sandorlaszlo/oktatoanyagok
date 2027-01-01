from auto import Auto

class Kolcsonzo:
    def __init__(self):
        self.autok: list[Auto] = []

    def felvesz(self, auto: Auto):
        self.autok.append(auto)

    def keres(self, rendszam):
        for a in self.autok:
            if a.rendszam == rendszam.strip().upper():
                return a
        return None

    def szabadok(self):
        eredmeny = []
        for a in self.autok:
            if a.szabad:
                eredmeny.append(a)
        return eredmeny

    def legtobbet_futott(self):
        legtobb = self.autok[0]
        for a in self.autok:
            if a.km > legtobb.km:
                legtobb = a
        return legtobb
