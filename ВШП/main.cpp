#include <iostream>
#include <string>
using namespace std;
struct Car {
    string brand;
    string model;
    double price;
};
void InputCars(Car cars[], int size) {
    for (int i = 0; i < size; ++i) {
        cout << "Введите данные для автомобиля " << i + 1 << ":" << endl;

        cout << "Марка: ";
        cin >> cars[i].brand;

        cout << "Модель: ";
        cin >> cars[i].model;

        cout << "Год выпуска: ";
        cin >> cars[i].year;

        cout << "Цена: ";
        cin >> cars[i].price;

        cout << endl;
    }
}

void PrintCars(const Car cars[], int size) {
    cout << "\n--- Список всех автомобилей ---" << endl;
    for (int i = 0; i < size; i++) {
        cout << "Автомобиль #" << i + 1 << ": "
             << cars[i].brand << " "
             << cars[i].model << ", "
             << cars[i].year << " г., "
             << cars[i].price << " руб." << endl;
    }
    cout << "-------------------------------" << endl;
}

int FindNewestCar(const Car cars[], int size) {
    if (size <= 0) return -1;

    int newestIndex = 0;
    for (int i = 1; i < size; ++i) {
        if (cars[i].year > cars[newestIndex].year) {
            newestIndex = i;
        }
    }
    return newestIndex;
}

int main() {
    const int SIZE = 5;
    Car cars[SIZE];
    InputCars(cars, SIZE);
    PrintCars(cars, SIZE);
    int newestIndex = FindNewestCar(cars, SIZE);
    if (newestIndex != -1) {
        cout << "\nСамый новый автомобиль:" << endl;
        cout << "Марка: " << cars[newestIndex].brand << endl;
        cout << "Модель: " << cars[newestIndex].model << endl;
        cout << "Год выпуска: " << cars[newestIndex].year << endl;
        cout << "Цена: " << cars[newestIndex].price << " руб." << endl;
    } else {
        cout << "Массив пуст." << endl;
    }

    return 0;
}
