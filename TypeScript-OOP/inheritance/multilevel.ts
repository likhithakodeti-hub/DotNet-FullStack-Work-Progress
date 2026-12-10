// MULTILEVEL INHERITANCE
// Manager inherits from Employee, and Employee inherits from Person.

class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayPerson(): void {
        console.log(`Name: ${this.name}`);
    }
}

class Employee extends Person {
    employeeId: number;

    constructor(name: string, employeeId: number) {
        super(name);
        this.employeeId = employeeId;
    }

    displayEmployee(): void {
        this.displayPerson();
        console.log(`Employee ID: ${this.employeeId}`);
    }
}

class Manager extends Employee {
    department: string;

    constructor(name: string, employeeId: number, department: string) {
        super(name, employeeId);
        this.department = department;
    }

    displayManager(): void {
        this.displayEmployee();
        console.log(`Department: ${this.department}`);
    }
}

const manager = new Manager("Ravi", 501, "IT");
console.log("--- Multilevel Inheritance ---");
manager.displayManager();

export {};
