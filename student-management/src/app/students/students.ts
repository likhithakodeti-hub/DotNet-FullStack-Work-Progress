
import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StudentCard } from '../student-card/student-card';
import { Student, students } from '../student';

@Component({
  selector: 'app-students',
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students {
  allStudents: Student[] = students;
  filteredStudents: Student[] = students;

  constructor(private route: ActivatedRoute) {
    this.route.queryParamMap.subscribe(params => {
      const department = params.get('department');

      if (department) {
        this.filteredStudents = this.allStudents.filter(
          student => student.department === department
        );
      } else {
        this.filteredStudents = this.allStudents;
      }
    });
  }
}
