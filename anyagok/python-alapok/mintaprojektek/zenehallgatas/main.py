from hallgatas import Hallgatas
import statisztika as st

def main():
    lista = beolvas("hallgatas.csv")
    print(f"{len(lista)} lejátszás")

    dalok = {}
    eloadok = {}
    for h in lista:
        st.novel(dalok, h.cim)
        st.novel(eloadok, h.eloado, h.perc)

    print(f"Legtöbbször hallgatott dal: {', '.join(st.legnagyobbak(dalok))}")
    print("Előadók perc szerint:")
    for eloado in st.rendezve(eloadok):
        print(f"  {eloado:<10}{eloadok[eloado]:>4} perc {'#' * eloadok[eloado]}")

    stilus = input("Melyik stílus érdekel? ")
    percek = {}
    for h in lista:
        if h.stilus == stilus:
            st.novel(percek, h.cim, h.perc)
    if len(percek) == 0:
        print("Ilyet nem hallgattál.")
    for cim, perc in percek.items():
        print(f"  {cim}: {perc} perc")

    mentes(eloadok, "eloadok.csv")

def beolvas(fajlnev):
    lista: list[Hallgatas] = []
    with open(fajlnev, encoding="utf-8") as f:
        f.readline()
        for sor in f:
            lista.append(Hallgatas(sor))
    return lista

def mentes(stat, fajlnev):
    with open(fajlnev, "w", encoding="utf-8") as f:
        f.write("eloado;perc\n")
        for eloado in st.rendezve(stat):
            f.write(f"{eloado};{stat[eloado]}\n")

if __name__ == "__main__":
    main()
