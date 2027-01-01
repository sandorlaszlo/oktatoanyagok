# Hullámvasút: jegyár és beléptetés

MIN_MAGASSAG = 140              # cm
JEGYAR = 2400                   # Ft
FOTO_ARA = 900                  # Ft

# Bekérés
print("~~~ SÁRKÁNYREPÜLÉS ~~~")
nev = input("Név: ")
magassag = int(input("Magasság (cm): "))
kor = int(input("Életkor: "))
foto = input("Kérsz fotót (i/n)? ")

# 14 év alatt fél áron
ar = JEGYAR
if kor < 14:
    ar = ar // 2
    print("Gyerekkedvezmény: 50%")

# A fotó ára hozzáadódik
if foto == "i":
    ar += FOTO_ARA

# Felszállhat?
print()
if magassag >= MIN_MAGASSAG:
    print(f"{nev}, felszállhatsz!")
    print(f"Fizetendő: {ar} Ft")
else:
    hianyzik = MIN_MAGASSAG - magassag
    print(f"Sajnálom, {nev}, még {hianyzik} cm hiányzik.")
    print("Próbáld ki a körhintát!")

print("Köszönjük, hogy itt voltál.")
