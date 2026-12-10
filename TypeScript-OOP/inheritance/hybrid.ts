// HYBRID INHERITANCE
// Hybrid inheritance combines more than one inheritance pattern.
// Here, Employee extends Person (multilevel chain), while Developer and
// Manager both extend Employee (hierarchical branch).

class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayName(): void {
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
        this.displayName();
        console.log(`Employee ID: ${this.employeeId}`);
    }
}

class Developer extends Employee {
    programmingLanguage: string;

    constructor(name: string, employeeId: number, programmingLanguage: string) {
        super(name, employeeId);
        this.programmingLanguage = programmingLanguage;
    }

    displayDeveloper(): void {
        this.displayEmployee();
        console.log(`Programming Language: ${this.programmingLanguage}`);
    }
}

class Manager extends Employee {
    teamSize: number;

    constructor(name: string, employeeId: number, teamSize: number) {
        super(name, employeeId);
        this.teamSize = teamSize;
    }

    displayManager(): void {
        this.displayEmployee();
        console.log(`Team Size: ${this.teamSize}`);
    }
}

const developer = new Developer("Meena", 701, "TypeScript");
const manager = new Manager("Arjun", 702, 8);

console.log("--- Hybrid Inheritance ---");
developer.displayDeveloper();
manager.displayManager();

export {};
