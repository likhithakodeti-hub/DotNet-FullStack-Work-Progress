"use strict";
// MULTILEVEL INHERITANCE
// Manager inherits from Employee, and Employee inherits from Person.
Object.defineProperty(exports, "__esModule", { value: true });
class Person {
    constructor(name) {
        this.name = name;
    }
    displayPerson() {
        console.log(`Name: ${this.name}`);
    }
}
class Employee extends Person {
    constructor(name, employeeId) {
        super(name);
        this.employeeId = employeeId;
    }
    displayEmployee() {
        this.displayPerson();
        console.log(`Employee ID: ${this.employeeId}`);
    }
}
class Manager extends Employee {
    constructor(name, employeeId, department) {
        super(name, employeeId);
        this.department = department;
    }
    displayManager() {
        this.displayEmployee();
        console.log(`Department: ${this.department}`);
    }
}
const manager = new Manager("Ravi", 501, "IT");
console.log("--- Multilevel Inheritance ---");
manager.displayManager();
