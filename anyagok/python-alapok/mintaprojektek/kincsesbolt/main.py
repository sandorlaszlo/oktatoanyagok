def main():
    szam = int(input("Szám: "))
    osztok = osztok_listaja(szam)
    kiir(szam, osztok)

def osztok_listaja(n):
    lista = []
    for i in range(1, n + 1):
        if n % i == 0:
            lista.append(i)
    return lista

def kiir(n, lista):
    print(f"{n} osztói: {lista}")
    if len(lista) == 2:
        print("Prímszám.")

main()
