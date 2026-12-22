
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function passwordStrengthValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value || '';

    if (!value) {
      return null;
    }

    const errors = {
      minLength: value.length < 6,
      uppercase: !/[A-Z]/.test(value),
      lowercase: !/[a-z]/.test(value),
      number: !/[0-9]/.test(value),
      specialCharacter: !/[!@#$%^&*(),.?":{}|<>_\-+=\[\]\\\/;'`~]/.test(value),
      whitespace: /\s/.test(value)
    };

    const hasError = Object.values(errors).some(error => error);

    return hasError ? { passwordStrength: errors } : null;
  };
}
