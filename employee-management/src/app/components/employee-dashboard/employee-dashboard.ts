import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth';
import { Employee } from '../../models/employee.model';
import { Task } from '../../models/task.model';
import { employees } from '../../data/employees';
import { tasks } from '../../data/tasks';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  currentEmployee: Employee | undefined;
  employeeTasks: Task[] = [];

  constructor(private auth: Auth) {

    const loggedInUser = this.auth.getCurrentUser();

    if (loggedInUser) {

      this.currentEmployee = employees.find(
        emp => emp.email === loggedInUser.email
      );

      if (this.currentEmployee) {
        this.employeeTasks = tasks.filter(
          task => task.assignedTo === this.currentEmployee?.id
        );
      }

    }

  }

}