
import type { Employee } from "./Employee.js";

// Department Class
export class Department {

    departmentId: number;
    departmentName: string;

    // Array of Employees
    employees: Employee[] = [];

    constructor(
        departmentId: number,
        departmentName: string
    ) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
    }

    addEmployee(employee: Employee): void {

        this.employees.push(employee);

        console.log(
            `${employee.name} added to ${this.departmentName} department`
        );
    }

    displayDepartment(): void {

        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Total Employees:", this.employees.length);
    }
}

// Default Export
export default Department;
