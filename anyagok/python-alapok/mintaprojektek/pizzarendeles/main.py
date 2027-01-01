# Pizzarendelés felvétele

KISZALLITAS_KM = 200            # Ft kilométerenként
VONAL = "-" * 34

# 1. Bekérés
print("*** PIZZAFUTÁR ***")
nev = input("Név: ")
pizza = input("Melyik pizzát kéred? ")
db = int(input("Hány darabot? "))
ar = int(input("Egy pizza ára (Ft): "))
tavolsag = float(input("Távolság (km): ").replace(",", "."))

# 2. Számolás
pizzak_ara = db * ar
kiszallitas = tavolsag * KISZALLITAS_KM
fizetendo = pizzak_ara + kiszallitas

# 3. Kiírás
print()
print(VONAL)
print(f"Megrendelő:  {nev}")
print(f"Tétel:       {db} x {pizza}")
print(f"Pizzák ára:  {pizzak_ara} Ft")
print(f"Kiszállítás: {kiszallitas} Ft")
print(f"Fizetendő:   {fizetendo} Ft")
print(VONAL)
print("Köszönjük a rendelést!")
