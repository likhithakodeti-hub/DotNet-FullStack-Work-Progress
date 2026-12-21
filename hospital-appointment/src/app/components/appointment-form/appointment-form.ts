
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Appointment } from '../../models/appointment.model';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output() appointmentAdded = new EventEmitter<Appointment>();

  patientName = '';
  email = '';
  phone = '';
  age: number | null = null;
  gender = '';
  department = '';
  doctorName = '';
  appointmentDate = '';
  appointmentTime = '';
  reason = '';
  termsAccepted = false;

  departments = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Pediatrics'
  ];

  doctors: { [key: string]: string[] } = {
    'General Medicine': ['Dr. Ravi Kumar', 'Dr. Priya'],
    'Cardiology': ['Dr. Arjun', 'Dr. Meera'],
    'Dermatology': ['Dr. Sneha', 'Dr. Kiran'],
    'Orthopedics': ['Dr. Rajesh', 'Dr. Anjali'],
    'Pediatrics': ['Dr. Lakshmi', 'Dr. Varun']
  };

  availableDoctors: string[] = [];

  today = new Date().toISOString().split('T')[0];

  onDepartmentChange(): void {
    this.availableDoctors = this.doctors[this.department] || [];
    this.doctorName = '';
  }

  submitAppointment(): void {

    const appointment: Appointment = {
      id: Date.now(),
      patientName: this.patientName,
      email: this.email,
      phone: this.phone,
      age: Number(this.age),
      gender: this.gender,
      department: this.department,
      doctorName: this.doctorName,
      appointmentDate: this.appointmentDate,
      appointmentTime: this.appointmentTime,
      reason: this.reason,
      status: 'Confirmed'
    };

    this.appointmentAdded.emit(appointment);
    this.resetAppointmentForm();
  }

  resetAppointmentForm(): void {
    this.patientName = '';
    this.email = '';
    this.phone = '';
    this.age = null;
    this.gender = '';
    this.department = '';
    this.doctorName = '';
    this.appointmentDate = '';
    this.appointmentTime = '';
    this.reason = '';
    this.termsAccepted = false;
    this.availableDoctors = [];
  }

  focusPatientName(): void {
    const input = document.getElementById('patientName');
    input?.focus();
  }
}
