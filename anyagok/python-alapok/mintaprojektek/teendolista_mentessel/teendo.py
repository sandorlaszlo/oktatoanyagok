class Teendo:
    def __init__(self, szoveg, kesz=False):
        self.szoveg = szoveg
        self.kesz = kesz

    def pipal(self):
        self.kesz = not self.kesz

    def jel(self):
        return "x" if self.kesz else "-"

    def __str__(self):
        return f"[{self.jel()}] {self.szoveg}"
