# 🏧 Bank User — Simulateur de distributeur (ATM) en C#

Application **console** en C# qui simule le fonctionnement d'un distributeur automatique de billets : l'utilisateur « insère » sa carte, saisit son code PIN, puis peut déposer de l'argent, en retirer ou consulter son solde.

> ⚠️ Projet d'apprentissage. Toutes les données (cartes, codes PIN, soldes, noms) sont **fictives** et écrites directement dans le code.

---

## ✨ Fonctionnalités

| N° | Option | Description |
|----|--------|-------------|
| 1 | **Deposit** | Ajoute un montant au solde |
| 2 | **Withdraw** | Retire un montant, avec refus si le solde est insuffisant |
| 3 | **Show Balance** | Affiche le solde actuel |
| 4 | **Exit** | Quitte l'application |

Autres comportements :

- Authentification en deux étapes : **numéro de carte**, puis **code PIN**.
- Message d'erreur et nouvelle saisie si la carte n'est pas reconnue ou si le PIN est incorrect.
- Cinq titulaires de cartes fictifs enregistrés au démarrage.

---

## 🖥️ Aperçu

```text
welcome to a simpel ATM
Please inser your debit card
1547825484761254
Please enter your pin :
1234
welcome John
Please choose from one of the following options...
1. Deposit
2. Withdraw
3. Show Balance
4. Exit
3
current balance: 150,31
```

---

## 🧰 Prérequis

- [.NET SDK](https://dotnet.microsoft.com/download) compatible avec le projet (le projet cible actuellement **.NET Core 3.1**, voir le fichier `bank user.csproj`)
- Ou **Visual Studio** avec la charge de travail « Développement .NET Desktop »
- [Git](https://git-scm.com/) pour cloner le dépôt

---

## 🚀 Installation et exécution

**1. Cloner le dépôt**

```bash
git clone https://github.com/Tab-Tarek3600/bank-user.git
cd bank-user
```

**2. Lancer le programme**

```bash
dotnet run
```

Ou, dans Visual Studio : ouvrir `bank user.sln`, puis appuyer sur **F5**.

---

## 🔑 Compte de test

| Champ | Valeur |
|-------|--------|
| Numéro de carte | `1547825484761254` |
| Code PIN | `1234` |
| Titulaire | John Griffith |

D'autres cartes fictives sont définies dans `Program.cs`.

---

## 🗂️ Structure du projet

```text
bank-user/
├── Program.cs          # Classe cardholder + programme principal
├── bank user.csproj    # Configuration du projet .NET
├── bank user.sln       # Solution Visual Studio
└── .gitignore
```

---

## 🧠 Concepts C# utilisés

1. **Classe et encapsulation** : la classe `cardholder` avec des attributs privés, des accesseurs (`get...`) et des modificateurs (`set...`)
2. **Collections** : `List<cardholder>`
3. **LINQ** : `FirstOrDefault` pour retrouver une carte
4. **Fonctions locales** : `deposit`, `withdraw`, `balance`, `printOptions`
5. **Boucles et gestion d'erreurs** : `while`, `do...while`, `try...catch`

---

## ⚠️ Limites connues et pistes d'amélioration

- [ ] **Persistance** : les soldes ne sont pas sauvegardés, ils reviennent à leur valeur initiale à chaque lancement (fichier JSON ou base de données possible).
- [ ] **Validation des montants** : un montant négatif ou un texte non numérique n'est pas contrôlé (utiliser `double.TryParse` et refuser les montants ≤ 0).
- [ ] **Sécurité du PIN** : le nombre de tentatives est illimité et le PIN est saisi en clair (ajouter un blocage de la carte après 3 essais, masquer la saisie).
- [ ] **Données en dur** : charger les titulaires depuis un fichier plutôt que dans le code.
- [ ] **Structure du code** : séparer la classe `cardholder` de la logique de l'ATM dans des fichiers distincts.
- [ ] **Menu** : une saisie invalide répète la dernière option choisie, au lieu d'afficher un message d'erreur.

---

## 👤 Auteur

**Tab-Tarek3600** — [GitHub](https://github.com/Tab-Tarek3600)
