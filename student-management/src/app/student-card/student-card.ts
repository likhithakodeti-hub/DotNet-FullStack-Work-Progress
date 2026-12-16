
import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Student } from '../student';

@Component({
  selector: 'app-student-card',
  imports: [RouterLink],
  templateUrl: './student-card.html',
  styleUrl: './student-card.css'
})
export class StudentCard {
  @Input() student!: Student;
}
