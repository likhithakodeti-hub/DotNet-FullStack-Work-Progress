// SINGLE INHERITANCE
// One child class (Student) inherits from one parent class (Person).

class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayPersonDetails(): void {
        console.log(`Name: ${this.name}`);
    }
}

class Student extends Person {
    rollNumber: number;

    constructor(name: string, rollNumber: number) {
        super(name); // Calls the parent class constructor.
        this.rollNumber = rollNumber;
    }

    displayStudentDetails(): void {
        this.displayPersonDetails();
        console.log(`Roll Number: ${this.rollNumber}`);
    }
}

const student = new Student("Anu", 101);
console.log("--- Single Inheritance ---");
student.displayStudentDetails();

export {};
