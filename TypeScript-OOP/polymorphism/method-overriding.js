"use strict";
// METHOD OVERRIDING - RUNTIME POLYMORPHISM
// A child class provides its own implementation of a parent class method.
Object.defineProperty(exports, "__esModule", { value: true });
class Animal {
    sound() {
        console.log("Animal makes a sound.");
    }
}
class Dog extends Animal {
    sound() {
        console.log("Dog barks.");
    }
}
class Cat extends Animal {
    sound() {
        console.log("Cat meows.");
    }
}
// Parent-class references hold child-class objects.
// The method that runs is selected at runtime based on the actual object.
const animals = [new Animal(), new Dog(), new Cat()];
console.log("--- Method Overriding (Runtime Polymorphism) ---");
for (const animal of animals) {
    animal.sound();
}
