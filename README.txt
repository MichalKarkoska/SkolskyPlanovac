ŠKOLSKÝ PLÁNOVAČ ÚLOH

O projekte:
Windows Forms aplikácia na evidenciu školských úloh. Umožňuje pridávať úlohy, priradiť predmet, prioritu, termín a poznámku, filtrovať úlohy, označiť ich ako splnené a odstrániť ich. Zobrazuje priebeh plnenia a automaticky ukladá údaje.

Použité komponenty:
- TextBox: názov úlohy a poznámka
- ComboBox: predmet, priorita a filter
- DateTimePicker: termín odovzdania
- Button: pridanie, splnenie, odstránenie a zobrazenie poznámky
- DataGridView: prehľad úloh v tabuľke
- ProgressBar: percentuálny priebeh splnených úloh
- ErrorProvider: upozornenie na nesprávny vstup
- Label, GroupBox: popisy a rozdelenie rozhrania

Spustenie vo Visual Studio:
1. Rozbaľ ZIP súbor.
2. Otvor SkolskyPlanovac.csproj vo Visual Studio 2022 / Visual Studio Insiders.
3. Ak sa zobrazí výzva na inštaláciu .NET Framework 4.8 Developer Pack, nainštaluj ho.
4. Stlač F5 alebo klikni na Start.

Ukladanie:
Úlohy sa ukladajú automaticky do %LOCALAPPDATA%\SkolskyPlanovac\ulohy.xml.

Poznámka:
Projekt cieli na .NET Framework 4.8 a používa klasický Windows Forms.
