
import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Student, students } from '../student';

@Component({
  selector: 'app-student-details',
  imports: [],
  templateUrl: './student-details.html',
  styleUrl: './student-details.css'
})
export class StudentDetails {
  student?: Student;

  constructor(private route: ActivatedRoute) {
    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));

      this.student = students.find(student => student.id === id);
    });
  }
}
