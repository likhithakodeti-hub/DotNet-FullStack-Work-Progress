
import Employee from "../models/Employee.js";
import { LogMethod } from "../decorators/LogMethod.js";

export class EmployeeService {

    // Array of Employee Objects
    private employees: Employee[] = [];

    // Function with Parameter and Return Type
    @LogMethod
    addEmployee(employee: Employee): void {

        this.employees.push(employee);

        console.log(
            `${employee.name} added successfully!`
        );
    }

    @LogMethod
    displayEmployees(): Employee[] {

        console.log("Employee List:");

        this.employees.forEach((employee) => {
            employee.displayDetails();
        });

        return this.employees;
    }

    @LogMethod
    updateSalary(
        employeeId: string,
        newSalary: number
    ): void {

        const employee = this.employees.find(
            (emp) => emp.employeeId === employeeId
        );

        if (employee) {

            employee.updateSalary(newSalary);

        } else {

            console.log("Employee not found!");
        }
    }

    @LogMethod
    removeEmployee(employeeId: string): void {

        const index = this.employees.findIndex(
            (emp) => emp.employeeId === employeeId
        );

        if (index !== -1) {

            const removed = this.employees.splice(index, 1);

            console.log(
                `${removed[0]?.name} removed successfully!`
            );

        } else {

            console.log("Employee not found!");
        }
    }
}

// Default Export
export default EmployeeService;
