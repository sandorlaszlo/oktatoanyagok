# Köridők: nyers adatsorokból eredménylista

SOROK = [
    "  Kovács Lili ;1:23.45;1:21.90;1:24.10",
    "nagy MÁTÉ;1:20.05;1:22.60;1:19.98",
    "Tóth Zsófi;0:59.90;1:30.00;1:25.15",
]

def main():
    nevek = []
    legjobbak = []
    for sor in SOROK:
        adatok = sor.split(";")
        nevek.append(nev_tisztitas(adatok[0]))
        legjobbak.append(legjobb_kor(adatok[1:]))

    rendez(legjobbak, nevek)

    print(f"{'Hely':<6}{'Név':<14}{'Legjobb kör':>11}{'Hátrány':>10}")
    for i in range(len(nevek)):
        hatrany = legjobbak[i] - legjobbak[0]
        print(f"{i + 1:<6}{nevek[i]:<14}{szovegge(legjobbak[i]):>11}{hatrany:>10.2f}")

def nev_tisztitas(nev):
    darabok = []
    for d in nev.lower().split():
        darabok.append(d[0].upper() + d[1:])
    return " ".join(darabok)

def masodpercbe(ido):
    perc, mp = ido.split(":")
    return int(perc) * 60 + float(mp)

def szovegge(mp):
    return f"{int(mp // 60)}:{mp % 60:05.2f}"

def legjobb_kor(idok):
    legjobb = masodpercbe(idok[0])
    for ido in idok:
        mp = masodpercbe(ido)
        if mp < legjobb:
            legjobb = mp
    return legjobb

def rendez(idok, nevek):
    for i in range(len(idok) - 1):
        hely = i
        for j in range(i + 1, len(idok)):
            if idok[j] < idok[hely]:
                hely = j
        idok[i], idok[hely] = idok[hely], idok[i]
        nevek[i], nevek[hely] = nevek[hely], nevek[i]

main()
