"""A teendők adatai és műveletei. A két lista azonos indexű elemei összetartoznak."""

szovegek = []
keszek = []

def uj(szoveg):
    szovegek.append(szoveg)
    keszek.append(False)

def pipal(i):
    keszek[i] = not keszek[i]

def torol(i):
    keszek.pop(i)
    return szovegek.pop(i)

def hatravan():
    db = 0
    for kesz in keszek:
        if not kesz:
            db += 1
    return db

def sorok():
    """A lista kiírható soraival tér vissza."""
    eredmeny = []
    for i in range(len(szovegek)):
        jel = "x" if keszek[i] else " "
        eredmeny.append(f"{i + 1}. [{jel}] {szovegek[i]}")
    return eredmeny
