
import { LogClass } from "../decorators/LogClass.js";
import { Required, validateRequired } from "../decorators/Required.js";
import { LogMethod } from "../decorators/LogMethod.js";

// Type Alias and Union Type
export type EmployeeStatus =
    "Active" | "OnLeave" | "Resigned";

// Interface
export interface EmployeeInput {
    employeeId: string;
    name: string;
    email: string;
    salary: number;
    department: string;
    status: EmployeeStatus;
    phone?: string;
}

// Class Decorator
@LogClass
export class Employee {

    // Property Decorators
    @Required
    employeeId: string = "";

    @Required
    name: string = "";

    @Required
    email: string = "";

    // Primitive Types
    salary: number = 0;
    department: string = "";
    status: EmployeeStatus = "Active";
    isActive: boolean = true;

    // Optional Property
    phone?: string;

    // Object Type
    address: {
        city: string;
        state: string;
    } = {
        city: "",
        state: ""
    };

    constructor(data: EmployeeInput) {

        this.employeeId = data.employeeId;
        this.name = data.name;
        this.email = data.email;
        this.salary = data.salary;
        this.department = data.department;
        this.status = data.status;
        if (data.phone !== undefined) {
            this.phone = data.phone;
        }

        // Validate required properties
        validateRequired(this);
    }

    // Method Decorator
    @LogMethod
    displayDetails(): void {

        console.log("Employee Details");
        console.log("ID:", this.employeeId);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
        console.log("Salary:", this.salary);
        console.log("Department:", this.department);
        console.log("Status:", this.status);
    }

    // Method Decorator
    @LogMethod
    updateSalary(newSalary: number): void {

        this.salary = newSalary;

        console.log("Salary Updated:", this.salary);
    }
}

// Default Export
export default Employee;
