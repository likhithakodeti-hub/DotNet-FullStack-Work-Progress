
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function emailDomainValidator(allowedDomains: string[]): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const domain = value.split('@')[1]?.toLowerCase();

    if (!domain || !allowedDomains.includes(domain)) {
      return { invalidEmailDomain: true };
    }

    return null;
  };
}
