class Auto:
    def __init__(self, rendszam: str, tipus: str, napi_dij: int, km: int = 0):
        self.rendszam = rendszam
        self.tipus = tipus
        self.napi_dij = napi_dij
        self.km = km
        self.szabad = True

    def kiad(self):
        """Hamis, ha már kiadták."""
        if not self.szabad:
            return False
        self.szabad = False
        return True

    def visszavesz(self, megtett_km):
        self.szabad = True
        self.km += megtett_km

    def __str__(self):
        allapot = "szabad" if self.szabad else "kiadva"
        return f"{self.rendszam}  {self.tipus:<16}{self.napi_dij:>6} Ft/nap  {self.km:>6} km  {allapot}"
