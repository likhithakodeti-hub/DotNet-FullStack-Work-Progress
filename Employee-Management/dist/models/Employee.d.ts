export type EmployeeStatus = "Active" | "OnLeave" | "Resigned";
export interface EmployeeInput {
    employeeId: string;
    name: string;
    email: string;
    salary: number;
    department: string;
    status: EmployeeStatus;
    phone?: string;
}
export declare class Employee {
    employeeId: string;
    name: string;
    email: string;
    salary: number;
    department: string;
    status: EmployeeStatus;
    isActive: boolean;
    phone?: string;
    address: {
        city: string;
        state: string;
    };
    constructor(data: EmployeeInput);
    displayDetails(): void;
    updateSalary(newSalary: number): void;
}
export default Employee;
//# sourceMappingURL=Employee.d.ts.map