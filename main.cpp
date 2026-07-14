//1
#include <iostream>
#include <string>

using namespace std;

class Phone {
private:
    string manufacturer;
    string model;
    double price;

public:
    Phone(string manuf, string mod, double pr) {
        manufacturer = manuf;
        model = mod;
        price = pr;
    }

    void Print() {
        cout << "Производитель: " << manufacturer << endl;
        cout << "Модель: " << model << endl;
        cout << "Цена: " << price << " руб." << endl;
        cout << "------------------------" << endl;
    }
};

int main() {
    setlocale(0, "");

    Phone phone1("Samsung", "Galaxy S24", 89990.0);
    Phone phone2("Apple", "iPhone 15", 109990.0);

    cout << "Телефон 1:" << endl;
    phone1.Print();

    cout << "Телефон 2:" << endl;
    phone2.Print();

    return 0;
}
  //2
#include <iostream>
#include <string>

using namespace std;

class BankAccount {
private:
    string owner;
    double balance;

public:
    void SetOwner(string a) {
        owner = a;
    }

    void SetBalance(double b) {
        if (b < 0) {
            cout << "Ошибка: баланс не может быть отрицательным!" << endl;
            return;
        }
        balance = b;
    }

    string GetOwner() {
        return owner;
    }

    double GetBalance() {
        return balance;
    }
};

int main() {
    setlocale(0, "");

    BankAccount account;

    account.SetOwner("Aboba Abobob");
    account.SetBalance(50000.0);

    cout << "Владелец: " << account.GetOwner() << endl;
    cout << "Баланс: " << account.GetBalance() << " руб." << endl;

    cout << endl;

    cout << "Попытка установить отрицательный баланс:" << endl;
    account.SetBalance(-1000.0);

    cout << "Баланс: " << account.GetBalance() << " руб." << endl;

    return 0;
}