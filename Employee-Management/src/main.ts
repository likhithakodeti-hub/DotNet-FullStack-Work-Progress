
import Employee, {
    type EmployeeInput
} from "./models/Employee.js";

import Department from "./models/Department.js";

import Manager from "./models/Manager.js";

import EmployeeService from "./services/EmployeeService.js";

// Application Starting
console.log("================================");
console.log(" EMPLOYEE MANAGEMENT APPLICATION");
console.log("================================");

// Create Employee Data
const employee1Data: EmployeeInput = {
    employeeId: "EMP101",
    name: "Rahul",
    email: "rahul@gmail.com",
    salary: 35000,
    department: "IT",
    status: "Active",
    phone: "9876543210"
};

const employee2Data: EmployeeInput = {
    employeeId: "EMP102",
    name: "Priya",
    email: "priya@gmail.com",
    salary: 40000,
    department: "HR",
    status: "Active"
};

// Create Employee Objects
const employee1 = new Employee(employee1Data);
const employee2 = new Employee(employee2Data);

// Create Manager
const managerData: EmployeeInput = {
    employeeId: "MGR101",
    name: "Arun",
    email: "arun@gmail.com",
    salary: 60000,
    department: "IT",
    status: "Active"
};

const manager = new Manager(managerData, 5);

// Create Department
const itDepartment = new Department(1, "IT");

const hrDepartment = new Department(2, "HR");

// Add Employees to Departments
itDepartment.addEmployee(employee1);
hrDepartment.addEmployee(employee2);

// Display Department Details
console.log("\n--- Department Details ---");

itDepartment.displayDepartment();
hrDepartment.displayDepartment();

// Manager Details
console.log("\n--- Manager Details ---");

manager.displayTeamDetails();

// Employee Service
const employeeService = new EmployeeService();

// Add Employees
console.log("\n--- Adding Employees ---");

employeeService.addEmployee(employee1);
employeeService.addEmployee(employee2);
employeeService.addEmployee(manager);

// Display Employees
console.log("\n--- Employee List ---");

employeeService.displayEmployees();

// Update Salary
console.log("\n--- Updating Salary ---");

employeeService.updateSalary("EMP101", 45000);

// Remove Employee
console.log("\n--- Removing Employee ---");

employeeService.removeEmployee("EMP102");

// Final Employee List
console.log("\n--- Final Employee List ---");

employeeService.displayEmployees();

console.log("\nApplication Executed Successfully!");
