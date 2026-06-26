# 🏦 Jednoduchý bankovní systém (C#)

Jednoduchá konzolová aplikace napsaná v jazyce **C#**, která simuluje základní funkce bankovního systému. Projekt byl vytvořen za účelem procvičení objektově orientovaného programování (OOP), práce se slovníky (`Dictionary`) a zpracování uživatelského vstupu.

> **Poznámka:** Jedná se o školní projekt určený pro výuku a procvičení programování.

---

## Funkce

- ✅ Založení nového bankovního účtu
- ✅ Automatické generování čísla účtu
- ✅ Vklad peněz
- ✅ Výběr peněz
- ✅ Zobrazení aktuálního zůstatku
- ✅ Ověření uživatele pomocí hesla
- ✅ Přehledné konzolové menu

---

## Použité technologie

- C#
- .NET Console Application
- Objektově orientované programování (OOP)

---

## Struktura projektu

```
Program
│
├── Banka
│   ├── ZaložÚčet()
│   ├── ProveďVklad()
│   ├── ProveďVýběr()
│   └── VypišZůstatek()
│
└── Účet
    ├── majitel
    ├── heslo
    ├── zůstatek
    ├── Vlož()
    ├── Vyber()
    └── vraťZůstatek()
```

---

## Jak aplikace funguje

1. Uživatel vytvoří nový účet zadáním jména a hesla.
2. Systém automaticky přidělí jedinečné číslo účtu.
3. Pomocí čísla účtu a hesla lze:
   - vložit peníze,
   - vybrat peníze,
   - zobrazit aktuální zůstatek.
4. Aplikace běží v konzoli, dokud uživatel nezvolí možnost ukončení.

---

## Ukázka menu

```text
1 - založení účtu
2 - vklad
3 - výběr
4 - zobrazení zůstatku
5 - ukončení aplikace
```

---

## Co jsem si na projektu procvičil

- vytváření tříd a objektů
- konstruktory
- práci s kolekcí `Dictionary`
- návrh jednoduché objektové architektury
- práci s metodami
- zpracování vstupu od uživatele
- základní principy objektově orientovaného programování
- vývoj konzolových aplikací v C#

---

## Možná vylepšení

Projekt by bylo možné rozšířit například o:

- lepší validaci vstupů,
- ukládání dat do souboru nebo databáze,
- historii transakcí,
- převody mezi účty,
- šifrování hesel,
- ošetření výjimek (`try-catch`),
- grafické uživatelské rozhraní (Windows Forms nebo WPF),
- jednotkové testy.

symchuk**

Projekt vytvořen jako školní práce pro procvičení programování v jazyce C#.
