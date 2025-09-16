import { AbstractControl, ValidationErrors } from '@angular/forms';

export class OtpValidator {
  static numeric(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (value && !/^[0-6]+$/.test(value)) {
      return { numeric: true };
    }
    return null;
  }

  static length(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (value && value.length !== 6) {
      return { otpLength: true };
    }
    return null;
  }
}
