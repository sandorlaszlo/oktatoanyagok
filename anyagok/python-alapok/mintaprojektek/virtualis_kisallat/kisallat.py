"""Egy virtuális kisállat. A jóllakottság és az energia 0 és 10 között mozog."""

class Kisallat:
    def __init__(self, nev):
        self.nev = nev
        self.jollakott = 5
        self.energia = 5
        self.kedv = 5

    def eszik(self):
        self.jollakott = korlat(self.jollakott + 4)

    def alszik(self):
        self.energia = korlat(self.energia + 5)
        self.jollakott = korlat(self.jollakott - 1)

    def jatszik(self):
        """Hamis, ha túl fáradt vagy éhes a játékhoz."""
        if self.energia < 3 or self.jollakott < 2:
            return False
        self.kedv = korlat(self.kedv + 3)
        self.energia = korlat(self.energia - 2)
        self.jollakott = korlat(self.jollakott - 1)
        return True

    def telik_az_ido(self):
        self.jollakott = korlat(self.jollakott - 1)
        self.kedv = korlat(self.kedv - 1)

    def megszokott(self):
        return self.jollakott == 0 or self.kedv == 0

    def __str__(self):
        return f"{self.nev}  étel {csik(self.jollakott)}  energia {csik(self.energia)}  kedv {csik(self.kedv)}"

def korlat(x):
    return max(0, min(10, x))

def csik(x):
    return "#" * x + "." * (10 - x)
