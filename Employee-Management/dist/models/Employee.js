var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
import { LogClass } from "../decorators/LogClass.js";
import { Required, validateRequired } from "../decorators/Required.js";
import { LogMethod } from "../decorators/LogMethod.js";
// Class Decorator
let Employee = class Employee {
    constructor(data) {
        // Property Decorators
        this.employeeId = "";
        this.name = "";
        this.email = "";
        // Primitive Types
        this.salary = 0;
        this.department = "";
        this.status = "Active";
        this.isActive = true;
        // Object Type
        this.address = {
            city: "",
            state: ""
        };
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
    displayDetails() {
        console.log("Employee Details");
        console.log("ID:", this.employeeId);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
        console.log("Salary:", this.salary);
        console.log("Department:", this.department);
        console.log("Status:", this.status);
    }
    // Method Decorator
    updateSalary(newSalary) {
        this.salary = newSalary;
        console.log("Salary Updated:", this.salary);
    }
};
__decorate([
    Required
], Employee.prototype, "employeeId", void 0);
__decorate([
    Required
], Employee.prototype, "name", void 0);
__decorate([
    Required
], Employee.prototype, "email", void 0);
__decorate([
    LogMethod
], Employee.prototype, "displayDetails", null);
__decorate([
    LogMethod
], Employee.prototype, "updateSalary", null);
Employee = __decorate([
    LogClass
], Employee);
export { Employee };
// Default Export
export default Employee;
//# sourceMappingURL=Employee.js.map