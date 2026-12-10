"use strict";
// HYBRID INHERITANCE
// Hybrid inheritance combines more than one inheritance pattern.
// Here, Employee extends Person (multilevel chain), while Developer and
// Manager both extend Employee (hierarchical branch).
Object.defineProperty(exports, "__esModule", { value: true });
class Person {
    constructor(name) {
        this.name = name;
    }
    displayName() {
        console.log(`Name: ${this.name}`);
    }
}
class Employee extends Person {
    constructor(name, employeeId) {
        super(name);
        this.employeeId = employeeId;
    }
    displayEmployee() {
        this.displayName();
        console.log(`Employee ID: ${this.employeeId}`);
    }
}
class Developer extends Employee {
    constructor(name, employeeId, programmingLanguage) {
        super(name, employeeId);
        this.programmingLanguage = programmingLanguage;
    }
    displayDeveloper() {
        this.displayEmployee();
        console.log(`Programming Language: ${this.programmingLanguage}`);
    }
}
class Manager extends Employee {
    constructor(name, employeeId, teamSize) {
        super(name, employeeId);
        this.teamSize = teamSize;
    }
    displayManager() {
        this.displayEmployee();
        console.log(`Team Size: ${this.teamSize}`);
    }
}
const developer = new Developer("Meena", 701, "TypeScript");
const manager = new Manager("Arjun", 702, 8);
console.log("--- Hybrid Inheritance ---");
developer.displayDeveloper();
manager.displayManager();
