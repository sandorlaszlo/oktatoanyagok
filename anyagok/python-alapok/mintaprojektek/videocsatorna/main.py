# Egy videócsatorna adatlapja

VONAL = "=" * 34                # konstans: nem változik

# Kiinduló adatok
csatorna = "Kódkuckó"           # str
alapitva = 2023                 # int
feliratkozok = 1250             # int
videok = 48                     # int
atlag_perc = 11.5               # float
elo_adas = False                # bool

print(VONAL)
print(f"   {csatorna} ({alapitva} óta)")
print(VONAL)
print(f"Feliratkozók:    {feliratkozok}")
print(f"Videók száma:    {videok}")
print(f"Átlagos hossz:   {atlag_perc} perc")
print(f"Élő adásban van: {elo_adas}")

# Élő adás indul, közben sokan feliratkoznak
elo_adas = True
uj_feliratkozok = 215
feliratkozok = feliratkozok + uj_feliratkozok
videok = videok + 1

print()
print("Élő adás indult!")
print(f"Élő adásban van: {elo_adas}")
print(f"Feliratkozók:    {feliratkozok} (+{uj_feliratkozok})")
print(f"Összes műsoridő: {videok * atlag_perc} perc")
print(VONAL)
