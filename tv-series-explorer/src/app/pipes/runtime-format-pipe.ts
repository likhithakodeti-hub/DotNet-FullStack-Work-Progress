
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'runtimeFormat',
  standalone: true
})
export class RuntimeFormatPipe implements PipeTransform {

  transform(runtime: number | null): string {

    if (runtime === null || runtime === undefined) {
      return 'Not Available';
    }

    const hours = Math.floor(runtime / 60);
    const minutes = runtime % 60;

    if (hours === 0) {
      return `${minutes} mins`;
    }

    if (minutes === 0) {
      return `${hours} ${hours === 1 ? 'hr' : 'hrs'}`;
    }

    return `${hours} ${hours === 1 ? 'hr' : 'hrs'} ${minutes} mins`;
  }
}