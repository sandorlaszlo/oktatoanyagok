# HIBÁS PROGRAM! Lefut, de rosszul számol. Öt hibát rejtettünk bele.

def main():
    termekek = ["tej", "kifli", "sajt"]
    arak = [420, 95, 1290]
    darabok = [2, 5, 1]

    osszeg = 0
    for i in range(len(termekek) - 1):
        ar = sorar(arak[i], darabok[i])
        print(f"{termekek[i]:<8}{darabok[i]:>3} db{ar:>7} Ft")
        osszeg = ar

    osszeg += szatyor(True)
    fizetendo = kerekit(osszeg)
    print(f"Fizetendő: {fizetendo} Ft")

    kapott = int(input("Kapott összeg: "))
    print(f"Visszajáró: {fizetendo - kapott} Ft")

def sorar(ar, db):
    osszeg = ar * db
    if db > 5:
        osszeg = round(osszeg * 0.9)
    return osszeg

def szatyor(kell):
    if kell:
        return 90
    return 0

def kerekit(osszeg):
    return osszeg // 5 * 5

main()
