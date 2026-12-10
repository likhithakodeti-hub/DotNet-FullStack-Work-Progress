"use strict";
// SINGLE INHERITANCE
// One child class (Student) inherits from one parent class (Person).
Object.defineProperty(exports, "__esModule", { value: true });
class Person {
    constructor(name) {
        this.name = name;
    }
    displayPersonDetails() {
        console.log(`Name: ${this.name}`);
    }
}
class Student extends Person {
    constructor(name, rollNumber) {
        super(name); // Calls the parent class constructor.
        this.rollNumber = rollNumber;
    }
    displayStudentDetails() {
        this.displayPersonDetails();
        console.log(`Roll Number: ${this.rollNumber}`);
    }
}
const student = new Student("Anu", 101);
console.log("--- Single Inheritance ---");
student.displayStudentDetails();
