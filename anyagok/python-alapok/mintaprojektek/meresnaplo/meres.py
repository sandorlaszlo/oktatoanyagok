LEGKISEBB = -40
LEGNAGYOBB = 50

class Meres:
    def __init__(self, nap, fok):
        if nap.strip() == "":
            raise ValueError("hiányzik a nap neve")
        if not LEGKISEBB <= fok <= LEGNAGYOBB:
            raise ValueError(f"{fok} fok nem lehetséges")
        self.nap = nap.strip()
        self.fok = fok

    def __str__(self):
        return f"{self.nap}: {self.fok:.1f} fok"

def szamma(szoveg):
    """Tizedesvesszős szöveg átalakítása. Rossz szövegnél ValueError."""
    return float(szoveg.replace(",", "."))
