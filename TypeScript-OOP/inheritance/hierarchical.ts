// HIERARCHICAL INHERITANCE
// Two child classes (Car and Bike) inherit from the same parent class (Vehicle).

class Vehicle {
    brand: string;

    constructor(brand: string) {
        this.brand = brand;
    }

    start(): void {
        console.log(`${this.brand} vehicle is starting.`);
    }
}

class Car extends Vehicle {
    numberOfDoors: number;

    constructor(brand: string, numberOfDoors: number) {
        super(brand);
        this.numberOfDoors = numberOfDoors;
    }

    displayCar(): void {
        this.start();
        console.log(`Number of doors: ${this.numberOfDoors}`);
    }
}

class Bike extends Vehicle {
    hasGear: boolean;

    constructor(brand: string, hasGear: boolean) {
        super(brand);
        this.hasGear = hasGear;
    }

    displayBike(): void {
        this.start();
        console.log(`Has gear: ${this.hasGear}`);
    }
}

const car = new Car("Toyota", 4);
const bike = new Bike("Honda", true);

console.log("--- Hierarchical Inheritance ---");
car.displayCar();
bike.displayBike();

export {};
