
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {

  employees = [
    { id: 1, name: 'Ravi', email: 'employee@gmail.com', department: 'IT' },
    { id: 2, name: 'Priya', email: 'priya@gmail.com', department: 'HR' },
    { id: 3, name: 'Arjun', email: 'arjun@gmail.com', department: 'Finance' },
    { id: 4, name: 'Sneha', email: 'sneha@gmail.com', department: 'IT' },
    { id: 5, name: 'Kiran', email: 'kiran@gmail.com', department: 'Testing' }
  ];

  tasks = [
    { id: 1, title: 'Complete Angular Assignment', status: 'Pending' },
    { id: 2, title: 'Learn TypeScript', status: 'In Progress' },
    { id: 3, title: 'Complete HTML Task', status: 'Completed' }
  ];

  
  getEmployeeByEmail(email: string) {
  return this.employees.find(emp => emp.email === email);
}

  getEmployees() {
    return this.employees;
  }

  getTasks() {
    return this.tasks;
  }
}