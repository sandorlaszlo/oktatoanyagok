"""Ellenőrzött bekérések."""

def nem_ures(kerdes):
    valasz = input(kerdes).strip()
    while valasz == "":
        valasz = input("Nem lehet üres. " + kerdes).strip()
    return valasz

def sorszam(kerdes, hossz):
    """1 és hossz közötti számot kér, és az indexet adja vissza."""
    valasz = input(kerdes).strip()
    while not valasz.isdigit() or not 1 <= int(valasz) <= hossz:
        valasz = input(f"1 és {hossz} közötti szám kell: ").strip()
    return int(valasz) - 1
