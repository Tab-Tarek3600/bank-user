# 🏧 Bank User — ATM Simulator in C#
 
A C# **console** application that simulates an automated teller machine (ATM): the user "inserts" their card, enters their PIN, and can then deposit money, withdraw it or check their balance.
 
> ⚠️ Learning project. All data (cards, PINs, balances, names) is **fictitious** and hard-coded.
 
---
 
## ✨ Features
 
| No. | Option | Description |
|-----|--------|-------------|
| 1 | **Deposit** | Adds an amount to the balance |
| 2 | **Withdraw** | Withdraws an amount, and refuses if the balance is insufficient |
| 3 | **Show Balance** | Displays the current balance |
| 4 | **Exit** | Quits the application |
 
Other behavior:
 
- Two-step authentication: **card number**, then **PIN**.
- An error message and a new prompt if the card is not recognized or the PIN is incorrect.
- Five fictitious cardholders are registered at startup.
 
---
 
## 🖥️ Preview
 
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
 
## 🧰 Prerequisites
 
- A [.NET SDK](https://dotnet.microsoft.com/download) compatible with the project (it currently targets **.NET Core 3.1**, see the `bank user.csproj` file)
- Or **Visual Studio** with the ".NET desktop development" workload
- [Git](https://git-scm.com/) to clone the repository
 
---
 
## 🚀 Installation and Running
 
**1. Clone the repository**
 
```bash
git clone https://github.com/Tab-Tarek3600/bank-user.git
cd bank-user
```
 
**2. Run the program**
 
```bash
dotnet run
```
 
Or, in Visual Studio: open `bank user.sln`, then press **F5**.
 
---
 
## 🔑 Test Account
 
| Field | Value |
|-------|-------|
| Card number | `1547825484761254` |
| PIN | `1234` |
| Cardholder | John Griffith |
 
Other fictitious cards are defined in `Program.cs`.
 
---
 
## 🗂️ Project Structure
 
```text
bank-user/
├── Program.cs          # cardholder class + main program
├── bank user.csproj    # .NET project configuration
├── bank user.sln       # Visual Studio solution
└── .gitignore
```
 
---
 
## 🧠 C# Concepts Used
 
1. **Class and encapsulation**: the `cardholder` class with private attributes, getters (`get...`) and setters (`set...`)
2. **Collections**: `List<cardholder>`
3. **LINQ**: `FirstOrDefault` to find a card
4. **Local functions**: `deposit`, `withdraw`, `balance`, `printOptions`
5. **Loops and error handling**: `while`, `do...while`, `try...catch`
 
---
 
## ⚠️ Known Limitations and Possible Improvements
 
- [ ] **Persistence**: balances are not saved, so they return to their initial values at each launch (a JSON file or a database could be used).
- [ ] **Amount validation**: negative amounts and non-numeric text are not checked (use `double.TryParse` and reject amounts ≤ 0).
- [ ] **PIN security**: the number of attempts is unlimited and the PIN is visible while typed (block the card after 3 attempts and mask the input).
- [ ] **Hard-coded data**: load cardholders from a file instead of the code.
- [ ] **Code structure**: move the `cardholder` class and the ATM logic into separate files.
- [ ] **Menu**: an invalid entry repeats the last chosen option instead of showing an error message.
 
---
 
## 👤 Author
 
**Tab-Tarek3600** — [GitHub](https://github.com/Tab-Tarek3600)
 
