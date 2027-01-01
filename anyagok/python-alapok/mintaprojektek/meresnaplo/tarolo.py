from meres import Meres, szamma

def betolt(fajlnev):
    """Visszaadja a méréseket és a hibás sorok listáját."""
    meresek = []
    hibak = []
    try:
        with open(fajlnev, encoding="utf-8") as f:
            f.readline()
            for sor in f:
                try:
                    a = sor.strip().split(";")
                    meresek.append(Meres(a[0], szamma(a[1])))
                except (ValueError, IndexError):
                    hibak.append(sor.strip())
    except FileNotFoundError:
        print("Még nincs mentett adat.")
    return meresek, hibak

def ment(fajlnev, meresek):
    with open(fajlnev, "w", encoding="utf-8") as f:
        f.write("nap;fok\n")
        for m in meresek:
            f.write(f"{m.nap};{str(m.fok).replace('.', ',')}\n")
