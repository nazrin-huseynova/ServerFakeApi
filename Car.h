#pragma once
#include <iostream>
using namespace std;
enum fuelType {
    diesel,
    petrol,
    electiric

};
struct Car {
    char* model;
    char* color;
    fuelType fuel;


    Car();
    
    ~Car();
   
    Car(const char* m, const char* c, fuelType f);
   
    Car(const Car& other);

   
    Car& operator=(const Car& other);


    void Print(const Car* allCars, int size);
    void carInfo(const Car* allCars, int size);

    void addCar(Car*& allCars, int& size);

    void deleteCar(Car*& allCars, int& size);

    void updateCar(Car* allCars, int size);
};

#pragma once
