
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'experienceLabel'
})
export class ExperienceLabelPipe implements PipeTransform {

  transform(value: string): string {

    if (value === 'Fresher') {
      return 'Entry-Level Candidate';
    }

    if (value === 'Experienced') {
      return 'Experienced Candidate';
    }

    return value;
  }
}
