#include<iostream>
#include "Car.h"
using namespace std;

int main()
{
    int size = 2;
    Car* allCars = new Car[size];
    allCars[0] = Car("BMW", "Red", fuelType(0));
    allCars[1] = Car("Toyato", " Black", fuelType(1));



    while (true) {

        int choice = 0;
        cout << " Secmek istediyiniz emeliyyati secin. (Konsula cixarmaq ucun - 0, Elave etmek ucun - 1, Silmek ucun - 2, Yenilemek ucun - 3)" << " " << " : " << " ";
        cin >> choice;
        if (choice == 0) {
            allCars->carInfo(allCars, size);
        }
        else if (choice == 1) {
            allCars->addCar(allCars, size);
            allCars->Print(allCars, size);
        }
        else if (choice == 2) {
            allCars->deleteCar(allCars, size);
            allCars->Print(allCars, size);
        }
        else if (choice == 3) {
            allCars->updateCar(allCars, size);
            allCars->carInfo(allCars, size);
        }
    }





}

