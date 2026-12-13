var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import Employee from "../models/Employee.js";
import { LogMethod } from "../decorators/LogMethod.js";
export class EmployeeService {
    constructor() {
        // Array of Employee Objects
        this.employees = [];
    }
    // Function with Parameter and Return Type
    addEmployee(employee) {
        this.employees.push(employee);
        console.log(`${employee.name} added successfully!`);
    }
    displayEmployees() {
        console.log("Employee List:");
        this.employees.forEach((employee) => {
            employee.displayDetails();
        });
        return this.employees;
    }
    updateSalary(employeeId, newSalary) {
        const employee = this.employees.find((emp) => emp.employeeId === employeeId);
        if (employee) {
            employee.updateSalary(newSalary);
        }
        else {
            console.log("Employee not found!");
        }
    }
    removeEmployee(employeeId) {
        const index = this.employees.findIndex((emp) => emp.employeeId === employeeId);
        if (index !== -1) {
            const removed = this.employees.splice(index, 1);
            console.log(`${removed[0]?.name} removed successfully!`);
        }
        else {
            console.log("Employee not found!");
        }
    }
}
__decorate([
    LogMethod
], EmployeeService.prototype, "addEmployee", null);
__decorate([
    LogMethod
], EmployeeService.prototype, "displayEmployees", null);
__decorate([
    LogMethod
], EmployeeService.prototype, "updateSalary", null);
__decorate([
    LogMethod
], EmployeeService.prototype, "removeEmployee", null);
// Default Export
export default EmployeeService;
//# sourceMappingURL=EmployeeService.js.map