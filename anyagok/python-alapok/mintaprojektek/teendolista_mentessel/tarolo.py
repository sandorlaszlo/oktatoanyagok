"""Betöltés és mentés. Egy sor a fájlban: jel;szöveg"""
import os
from teendo import Teendo

FAJL = "teendok.txt"

def betolt():
    teendok = []
    if os.path.exists(FAJL):
        with open(FAJL, encoding="utf-8") as f:
            for sor in f:
                jel, szoveg = sor.strip().split(";", 1)
                teendok.append(Teendo(szoveg, jel == "x"))
    return teendok

def ment(teendok):
    with open(FAJL, "w", encoding="utf-8") as f:
        for t in teendok:
            f.write(f"{t.jel()};{t.szoveg}\n")
