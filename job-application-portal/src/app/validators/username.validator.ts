import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function usernameValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const validUsername = /^[A-Za-z][A-Za-z0-9_]*$/.test(value);

    return validUsername ? null : { invalidUsername: true };
  };
}