"""Szótárral dolgozó segédfüggvények, bármilyen programhoz."""

def novel(stat, kulcs, mennyivel=1):
    """A kulcs értékét növeli. Ha még nincs ilyen kulcs, létrehozza."""
    if kulcs not in stat:
        stat[kulcs] = mennyivel
    else:
        stat[kulcs] += mennyivel

def legnagyobbak(stat):
    """Az összes kulcs, amelyhez a legnagyobb érték tartozik."""
    eredmeny = []
    for kulcs, ertek in stat.items():
        if ertek == max(stat.values()):
            eredmeny.append(kulcs)
    return eredmeny

def rendezve(stat):
    """A kulcsok érték szerint csökkenő sorrendben."""
    def ertek_szerint(kulcs):
        return stat[kulcs]
    return sorted(stat, key=ertek_szerint, reverse=True)
