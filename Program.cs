using System;
using System.Collections.Generic;
using System.Linq;

public class cardholder
{
    //variable de la classe comme structure en C
    string cardNum;
    int pain;
    string firstName;
    string lastName;
    double balance;

    //fonction pour entrer les valeur directement
    public cardholder(string cardNum, int pain, string firstName,string lastName,double balance)
    {
        this.cardNum = cardNum;
        this.pain = pain;
        this.firstName = firstName;
        this.lastName = lastName;
        this.balance = balance;
    }

    //les fonction qui retourne les valeur
    public string getNum()
    {
        return cardNum;
    }
    
    public int getpain()
    {
        return pain;
    }

    public string getfirstName()
    {
        return firstName;
    }

    public string getlastName()
    {
        return lastName;
    }

    public double getbalance()
    {
        return balance;
    }

    //fonction pour mise a jourer les valeur 
    public void setcardNum(string newcardNum)
    {
        cardNum = newcardNum;
    }

    public void setpain(int newpain)
    {
        pain = newpain;
    }

    public void setFirstName(string newFirstName)
    {
        firstName = newFirstName;
    }

    public void setlastName(string newlastName)
    {
        lastName = newlastName;
    }

    public void setbalance(double newbalance)
    {
        balance = newbalance;
    }
    //programme principale
    public static void Main(string[] args)
    {
        void printOptions()
        {
            Console.WriteLine("Please choose from one of the following options...");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Show Balance");
            Console.WriteLine("4. Exit");
        }

        //deposer de l'argent
        void deposit(cardholder currentuser)
        {
            Console.WriteLine("how much $$ you whould like to deposit :");
            double depose = double.Parse(Console.ReadLine());
            currentuser.setbalance(currentuser.getbalance() + depose);
            Console.WriteLine("thanks for your $$. your new balance is " + currentuser.getbalance());
        }

        //retirer de l'argent
        void withdraw(cardholder currentuser)
        {
            Console.WriteLine("how much $$ you whould like to whithdraw :");
            double withdraw = double.Parse(Console.ReadLine());
            if(currentuser.getbalance() < withdraw)
            {
                Console.WriteLine("insufficient balance :(");
            }
            else
            {
                currentuser.setbalance(currentuser.getbalance() - withdraw);
                Console.WriteLine("thank you :)");
            }
        }

        //montrer de l'argent
        void balance(cardholder currentuser)
        {
            Console.WriteLine("current balance: " + currentuser.getbalance());
        }

        //les gens enregistrer
        List<cardholder> cardholder = new List<cardholder>() ;
        cardholder.Add(new cardholder("1547825484761254", 1234, "John", "Griffith", 150.31));
        cardholder.Add(new cardholder("1245002514875963", 4321, "Ashley", "Jones", 321.13));
        cardholder.Add(new cardholder("1245876594875125", 9999, "Frida", "Dickerson", 105.59));
        cardholder.Add(new cardholder("9584765421548521", 2468, "Muneed", "Harding", 851.84));
        cardholder.Add(new cardholder("5487265984585554", 4826, "Dawn", "Smith", 54.27));

        Console.WriteLine("welcome to a simpel ATM ");
        //entrer numero de la carte
        Console.WriteLine("Please inser your debit card ");
        string cardNumber = " ";
        cardholder currentUser;
        
        while(true)
        {
            try
            {
                cardNumber = Console.ReadLine();
                currentUser = cardholder.FirstOrDefault(a => a.cardNum == cardNumber);
                if (currentUser != null) { break; }
                else { Console.WriteLine("Card not recognized. Please try again"); }
            }
            catch { Console.WriteLine("Card not recognized. Please try again"); }
        }

        //entrer le code de la carte
        Console.WriteLine("Please enter your pin :");
        int userpain = 0;
        while (true)
        {
            try
            {
                userpain = int.Parse(Console.ReadLine());
                if (currentUser.getpain() == userpain) { break; }
                else { Console.WriteLine("incorrect pin. Please try again"); }
            }
            catch { Console.WriteLine("incorrect pin. Please try again"); }
        }

        //les option
        Console.WriteLine("welcome " + currentUser.getfirstName());
        int option = 0;
        do
        {
            printOptions();
            try
            {
                option = int.Parse(Console.ReadLine());
            }
            catch { }
            if (option == 1) { deposit(currentUser); }
            else if (option == 2) { withdraw(currentUser); }
            else if (option == 3) { balance(currentUser); }
        }
        while (option != 4);
        Console.WriteLine("thank you have a nice day :)");
    }
}