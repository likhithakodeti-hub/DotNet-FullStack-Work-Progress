
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment.model';
import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [CommonModule, FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() cancelAppointment = new EventEmitter<number>();

  searchName = '';
  selectedDepartment = '';

  get filteredAppointments(): Appointment[] {

    return this.appointments.filter(appointment => {

      const nameMatch =
        appointment.patientName.toLowerCase()
          .includes(this.searchName.toLowerCase());

      const departmentMatch =
        !this.selectedDepartment ||
        appointment.department === this.selectedDepartment;

      return nameMatch && departmentMatch;

    });

  }

  departments = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Pediatrics'
  ];

  onCancel(id: number): void {
    this.cancelAppointment.emit(id);
  }

}
