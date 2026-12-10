# AQUEZIA Manager

Logiciel de gestion du cabinet AQUEZIA (suivi clients et prospects, lettres de mission).
Fonctionnement 100 % local : aucune donnée n'est envoyée à un service externe.

**Ce dépôt ne contient que le code. Aucune donnée de client ne doit jamais y être déposée.**

## Obtenir l'installateur

Onglet **Releases** (à droite de la page du dépôt) : télécharger le fichier `AQUEZIA-Manager-Setup-x.y.z.exe`, puis double-cliquer dessus.

## Organisation

- `src/AquEzia.Domain` : règles métier pures (montants, tarification...)
- `src/AquEzia.Shell` : interface Windows (WPF)
- `tests/` : tests automatiques
- `installer/` : script de l'installateur
