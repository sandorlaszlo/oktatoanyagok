from kisallat import Kisallat

def main():
    allat = Kisallat(input("Mi legyen a kisállatod neve? "))
    nap = 1
    print(allat)
    valasz = menu()
    while valasz != "0" and not allat.megszokott():
        match valasz:
            case "1":
                allat.eszik()
            case "2":
                if not allat.jatszik():
                    print("Most nincs ereje játszani.")
            case "3":
                allat.alszik()
        allat.telik_az_ido()
        nap += 1
        print(allat)
        if not allat.megszokott():
            valasz = menu()

    if allat.megszokott():
        print(f"{allat.nev} a {nap}. napon megszökött. Legközelebb figyelj rá jobban!")
    else:
        print(f"{nap} napig gondoskodtál róla. Viszlát!")

def menu():
    return input("1: etetés, 2: játék, 3: alvás, 0: kilépés > ").strip()

if __name__ == "__main__":
    main()
