# Számnyomozó: mindent kiderít egy számról

print("=== SZÁMNYOMOZÓ ===")

while True:
    szam = int(input("Szám (0 = kilépés): "))
    if szam == 0:
        print("Viszlát!")
        break

    # Osztók: darab és összeg
    db = 0
    osszeg = 0
    for i in range(1, szam + 1):
        if szam % i == 0:
            db += 1
            osszeg += i
    print(f"  Osztóinak száma: {db}, összege: {osszeg}")

    # Pontosan két osztó: prím. Az összegben önmaga is benne van.
    if db == 2:
        print("  Prímszám.")
    elif osszeg - szam == szam:
        print("  Tökéletes szám!")

    # Prímtényezők
    n = szam
    oszto = 2
    tenyezok = ""
    while n > 1:
        if n % oszto == 0:
            tenyezok += f"{oszto} "
            n //= oszto
        else:
            oszto += 1
    print(f"  Prímtényezői: {tenyezok}")

    # Kettes számrendszer
    n = szam
    kettes = ""
    while n > 0:
        kettes = str(n % 2) + kettes
        n //= 2
    print(f"  Kettes számrendszerben: {kettes}")
