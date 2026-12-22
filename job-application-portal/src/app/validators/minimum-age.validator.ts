import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function minimumAgeValidator(minimumAge: number): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const parts = value.split('-').map(Number);

    if (parts.length !== 3 || parts.some(isNaN)) {
      return { invalidDate: true };
    }

    const dob = new Date(parts[0], parts[1] - 1, parts[2]);

    if (
      dob.getFullYear() !== parts[0] ||
      dob.getMonth() !== parts[1] - 1 ||
      dob.getDate() !== parts[2]
    ) {
      return { invalidDate: true };
    }

    const today = new Date();

    if (dob > today) {
      return { futureDate: true };
    }

    let age = today.getFullYear() - dob.getFullYear();

    const birthdayNotReached =
      today.getMonth() < dob.getMonth() ||
      (today.getMonth() === dob.getMonth() &&
       today.getDate() < dob.getDate());

    if (birthdayNotReached) {
      age--;
    }

    return age >= minimumAge ? null : { minimumAge: true };
  };
}