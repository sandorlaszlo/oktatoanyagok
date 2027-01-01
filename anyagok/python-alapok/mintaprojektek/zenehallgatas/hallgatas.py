class Hallgatas:
    def __init__(self, sor):
        adatok = sor.strip().split(";")
        self.cim = adatok[0]
        self.eloado = adatok[1]
        self.stilus = adatok[2]
        self.perc = int(adatok[3])
