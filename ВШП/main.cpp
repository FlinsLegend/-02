//35
#include <iostream>
#include <locale>
#include <string>
using namespace std;

int main() {
    const int a = 4;
    const int b = 8;
    int arr[a][b];
    int sum = 0;

    cout << "Введите элементы массива 4x8:\n";
    for (int i = 0; i < a; i++) {
        for (int j = 0; j < b; j++) {
            cin >> arr[i][j];
        }
    }

    for (int i = 0; i < a; i++) {
        for (int j = 0; j < b; j++) {
            if (arr[i][j] % 2 == 0) {
                sum += arr[i][j];
            }
        }
    }

    cout << "Сумма всех четных элементов: " << sum << endl;







  //36
        const int a = 5;
        int arr[a][a];
        int sum = 0;

        cout << "Введите элементы массива 5x5:\n";
        for (int i = 0; i < a; i++) {
            for (int j = 0; j < a; j++) {
                cin >> arr[i][j];
            }
        }
        for (int i = 0; i < a; i++) {
            sum += arr[i][i];
        }

      cout << "Сумма элементов на главной диагонали: " << sum << endl;






    //37
    const int aboba1 = 7;
    const int aboba2 = 4;
    int arr[aboba1][aboba2];

    std::cout << "Введите элементы массива 7x4:\n";
    for (int i = 0; i < aboba1; i++) {
        for (int j = 0; j < aboba2; j++) {
            std::cin >> arr[i][j];
        }
    }


    int max_val = arr[0][0];
    int max_row = 0;
    int max_col = 0;

    for (int i = 0; i < aboba1; i++) {
        for (int j = 0; j < aboba2; j++) {
            if (arr[i][j] > max_val) {
                max_val = arr[i][j];
                max_row = i;
                max_col = j;
            }
        }
    }

   cout << "Максимальный элемент: " << max_val << endl;
    cout << "Номер строки: " << max_row << ", номер столбца: " << max_col << endl;

    return 0;
}