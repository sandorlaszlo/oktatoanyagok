# Strandbelépő-kalkulátor

print("~~~ HULLÁMFÜRDŐ ~~~")
nev = input("Név: ")
kor = int(input("Életkor: "))
nap = input("Milyen nap jössz? ").lower()
ora = int(input("Hány órakor érkezel? "))

if not 9 <= ora < 19:
    print("Ekkor zárva vagyunk. Nyitvatartás: 9-19.")
else:
    # Alapár életkor szerint
    if kor < 4:
        ar = 0
        tipus = "ingyenes"
    elif kor < 18:
        ar = 1800
        tipus = "diák"
    elif kor >= 65:
        ar = 1500
        tipus = "nyugdíjas"
    else:
        ar = 2800
        tipus = "felnőtt"

    # Napi felár vagy kedvezmény, az ingyenes jegyre nem vonatkozik
    if ar > 0:
        match nap:
            case "szombat" | "vasárnap":
                ar += 400
            case "hétfő":
                ar -= 300

    # Délutáni jegy: 16 órától fél ár
    if ora >= 16:
        ar //= 2
        tipus += ", délutáni"

    szekreny = input("Kérsz szekrényt 500 Ft-ért (i/n)? ").lower()
    if szekreny == "i":
        ar += 500

    print()
    print(f"Vendég: {nev}")
    print(f"Jegy:   {tipus}")
    print(f"Ára:    {ar} Ft")
