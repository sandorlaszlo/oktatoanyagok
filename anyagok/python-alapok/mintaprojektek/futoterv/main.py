# Futóterv: hétről hétre kicsit többet, minden negyedik hét pihenő

NOVELES = 0.5        # ennyivel nő hetente a táv (km)

print("=== FUTÓTERV ===")
hetek = int(input("Hány hétre készüljön? "))
kezdo = float(input("Hány km-t futsz most? "))
print()

for het in range(1, hetek + 1):
    if het % 4 == 0:
        tav = kezdo
        megjegyzes = "pihenőhét"
    else:
        tav = kezdo + (het - 1) * NOVELES
        megjegyzes = ""

    csik = "#" * round(tav * 2)
    print(f"{het:>2}. hét {tav:>5.1f} km  {csik} {megjegyzes}")

print()
print("Sok sikert! A nyújtást ne hagyd ki.")
