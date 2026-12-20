import { Task } from '../models/task.model';

export const tasks: Task[] = [
  {
    id: 1,
    title: 'Complete Login Page',
    description: 'Develop and test the login page.',
    status: 'Completed',
    assignedTo: 102
  },
  {
    id: 2,
    title: 'Develop Employee Dashboard',
    description: 'Create the employee dashboard interface.',
    status: 'In Progress',
    assignedTo: 102
  },
  {
    id: 3,
    title: 'Update Employee Details',
    description: 'Review and update employee information.',
    status: 'Pending',
    assignedTo: 102
  },
  {
    id: 4,
    title: 'Prepare Monthly Report',
    description: 'Prepare the monthly department report.',
    status: 'Pending',
    assignedTo: 103
  }
];