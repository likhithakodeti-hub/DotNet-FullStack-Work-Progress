// Department Class
export class Department {
    constructor(departmentId, departmentName) {
        // Array of Employees
        this.employees = [];
        this.departmentId = departmentId;
        this.departmentName = departmentName;
    }
    addEmployee(employee) {
        this.employees.push(employee);
        console.log(`${employee.name} added to ${this.departmentName} department`);
    }
    displayDepartment() {
        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Total Employees:", this.employees.length);
    }
}
// Default Export
export default Department;
//# sourceMappingURL=Department.js.map