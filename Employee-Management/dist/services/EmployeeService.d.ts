import Employee from "../models/Employee.js";
export declare class EmployeeService {
    private employees;
    addEmployee(employee: Employee): void;
    displayEmployees(): Employee[];
    updateSalary(employeeId: string, newSalary: number): void;
    removeEmployee(employeeId: string): void;
}
export default EmployeeService;
//# sourceMappingURL=EmployeeService.d.ts.map