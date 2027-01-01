# Filmmaraton-tervező

import math

CSOMAG = 4                      # ennyi üdítő van egy csomagban

# Bekérés
print("=== FILMMARATON ===")
filmek = int(input("Hány filmet néztek? "))
hossz = int(input("Egy film átlagos hossza (perc): "))
kezdes = int(input("Hány órakor kezdtek? "))
fo = int(input("Hányan lesztek? "))

# Mennyi ideig tart?
osszes_perc = filmek * hossz
szunetek = (filmek - 1) * 15    # a filmek között 15 perc szünet
osszes_perc += szunetek
ora = osszes_perc // 60
perc = osszes_perc % 60

# Mikor ér véget? 24 óra után újra 0-tól számolunk.
veg_ora = (kezdes + ora) % 24

# Üdítő: fejenként filmenként egy, csomagban kapható
udito = fo * filmek
csomagok = math.ceil(udito / CSOMAG)

# A nap hány százaléka?
szazalek = osszes_perc / (24 * 60) * 100

print()
print(f"{'Teljes idő:':<18}{ora} óra {perc} perc")
print(f"{'Ebből szünet:':<18}{szunetek} perc")
print(f"{'Vége:':<18}{veg_ora}:{perc:02}")
print(f"{'Üdítő:':<18}{udito} doboz, {csomagok} csomag")
print(f"{'A napból:':<18}{szazalek:.1f}%")
