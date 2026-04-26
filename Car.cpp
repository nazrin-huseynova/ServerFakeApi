#include <iostream>
#include "Car.h"
using namespace std;

Car::Car() {
    model = nullptr;
    color = nullptr;
    fuel = fuelType(0);
}

Car:: ~Car() {
    delete[] model;
    delete[] color;
}

Car::Car(const char* m, const char* c, fuelType f) : Car() {
    model = new char[strlen(m) + 1];
    strcpy_s(model, strlen(m) + 1, m);
    color = new char[strlen(c) + 1];
    strcpy_s(color, strlen(c) + 1, c);
    fuel = f;
};


Car::Car(const Car& other) {
    model = new char[strlen(other.model) + 1];
    strcpy_s(model, strlen(other.model) + 1, other.model);
    color = new char[strlen(other.color) + 1];
    strcpy_s(color, strlen(other.color) + 1, other.color);
    fuel = other.fuel;
}


Car& Car:: operator=(const Car& other) {
    if (this == &other) return *this;

    if (model != nullptr) delete[] model;
    model = new char[strlen(other.model) + 1];
    strcpy_s(model, strlen(other.model) + 1, other.model);

    if (color != nullptr) delete[] color;
    color = new char[strlen(other.color) + 1];
    strcpy_s(color, strlen(other.color) + 1, other.color);
    fuel = other.fuel;

    return *this;

}

void Car::Print(const Car* allCars, int size) {
    for (int i = 0; i < size; i++) {
        cout << i << "." << " ";
        cout << allCars[i].model << endl;
    }

}
void Car::carInfo(const Car* allCars, int size) {
    for (int i = 0; i < size; i++) {
        cout << i << "." << " ";
        cout << allCars[i].model << " " << allCars[i].color << " " << allCars[i].fuel << endl;
    }

}

void Car::addCar(Car*& allCars, int& size) {
    Car* temp = new Car[size + 1];

    for (int i = 0; i < size; i++) {
        temp[i] = allCars[i];
    }
    char arr[10];
    cout << " Modeli daxil edin :";
    cin.ignore();
    cin.getline(arr, 10);
    delete[] temp[size].model;
    temp[size].model = new char[strlen(arr) + 1];
    strcpy_s(temp[size].model, strlen(arr) + 1, arr);

    cout << "Rengi daxil edin: ";
    cin.getline(arr, 10);
    delete[] temp[size].color;
    temp[size].color = new char[strlen(arr) + 1];
    strcpy_s(temp[size].color, strlen(arr) + 1, arr);

    int fuel_num;
    cout << "Yanacagi daxil edin (0-diesel,1-petrol,2-electric): ";
    cin >> fuel_num;
    temp[size].fuel = fuelType(fuel_num);

    delete[] allCars;
    allCars = temp;
    temp = nullptr;
    size++;
}

void Car::deleteCar(Car*& allCars, int& size) {
    Car* temp = new Car[size - 1];
    int index = 0;
    cout << " silmek istediyiniz masinin sirasini qeyd edin:" << endl;
    cin >> index;
    if (index < 0 || index >= size) cout << " sehv nomre";

    for (int i = 0; i < index; i++) {
        temp[i] = allCars[i];
    }
    for (int i = index; i < size - 1; i++) {
        temp[i] = allCars[i + 1];
    }
    delete[] allCars;
    allCars = temp;
    size--;
}

void Car::updateCar(Car* allCars, int size) {
    int index = 0;
    cout << " yenilemek istediyiniz masinin sirasini qeyd edin:" << endl;
    cin >> index;


    char temp[10];
    cout << " Yeni modeli daxil edin :";
    cin.ignore();
    cin.getline(temp, 10);
    delete[] allCars[index].model;
    allCars[index].model = new char[strlen(temp) + 1];
    strcpy_s(allCars[index].model, strlen(temp) + 1, temp);

    cout << "Yeni rengi daxil edin: ";
    cin.getline(temp, 10);
    delete[] allCars[index].color;
    allCars[index].color = new char[strlen(temp) + 1];
    strcpy_s(allCars[index].color, strlen(temp) + 1, temp);

    int fuel_num;
    cout << "Yeni yanacagi daxil edin (0-diesel,1-petrol,2-electric): ";
    cin >> fuel_num;
    allCars[index].fuel = fuelType(fuel_num);

}
