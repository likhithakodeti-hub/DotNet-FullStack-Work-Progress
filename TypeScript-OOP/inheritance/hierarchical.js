"use strict";
// HIERARCHICAL INHERITANCE
// Two child classes (Car and Bike) inherit from the same parent class (Vehicle).
Object.defineProperty(exports, "__esModule", { value: true });
class Vehicle {
    constructor(brand) {
        this.brand = brand;
    }
    start() {
        console.log(`${this.brand} vehicle is starting.`);
    }
}
class Car extends Vehicle {
    constructor(brand, numberOfDoors) {
        super(brand);
        this.numberOfDoors = numberOfDoors;
    }
    displayCar() {
        this.start();
        console.log(`Number of doors: ${this.numberOfDoors}`);
    }
}
class Bike extends Vehicle {
    constructor(brand, hasGear) {
        super(brand);
        this.hasGear = hasGear;
    }
    displayBike() {
        this.start();
        console.log(`Has gear: ${this.hasGear}`);
    }
}
const car = new Car("Toyota", 4);
const bike = new Bike("Honda", true);
console.log("--- Hierarchical Inheritance ---");
car.displayCar();
bike.displayBike();
