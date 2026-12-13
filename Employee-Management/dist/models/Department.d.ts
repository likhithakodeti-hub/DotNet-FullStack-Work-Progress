import type { Employee } from "./Employee.js";
export declare class Department {
    departmentId: number;
    departmentName: string;
    employees: Employee[];
    constructor(departmentId: number, departmentName: string);
    addEmployee(employee: Employee): void;
    displayDepartment(): void;
}
export default Department;
//# sourceMappingURL=Department.d.ts.map