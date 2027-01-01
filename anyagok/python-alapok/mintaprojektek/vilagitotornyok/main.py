class Torony:
    def __init__(self, nev, partszakasz, tipus, magassag, ev, latogatok):
        self.nev = nev
        self.partszakasz = partszakasz
        self.tipus = tipus
        self.magassag = magassag
        self.ev = ev
        self.latogatok = latogatok

tornyok = []
with open("tornyok.csv", encoding="utf-8") as f:
    f.readline()
    for sor in f:
        a = sor.strip().split(";")
        tornyok.append(Torony(a[0], a[1], a[2], int(a[3]), int(a[4]), int(a[5])))

print("3. feladat: Világítótornyok")
print(f"  3.3. feladat: A rendszerben {len(tornyok)} torony adatai szerepelnek.")

legtobb = tornyok[0]
for t in tornyok:
    if t.latogatok > legtobb.latogatok:
        legtobb = t
print("  3.4. feladat: A leglátogatottabb torony:")
print(f"    Neve: {legtobb.nev}")
print(f"    Partszakasz: {legtobb.partszakasz}")
print(f"    Látogatók száma: {legtobb.latogatok} fő")

tipus = input("  3.5. feladat: Kérek egy típust: ")
db = 0
for t in tornyok:
    if t.tipus == tipus:
        db += 1
if db > 0:
    print(f"    {db} darab ilyen típusú torony van.")
else:
    print("    Nincs ilyen típusú torony a rendszerben.")

print("  3.6. feladat: Partszakaszok szerinti statisztika:")
stat = {}
for t in tornyok:
    if t.partszakasz not in stat:
        stat[t.partszakasz] = 1
    else:
        stat[t.partszakasz] += 1
for partszakasz, db in stat.items():
    print(f"    {partszakasz}: {db} torony")
