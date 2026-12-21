
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})
export class ShortDescriptionPipe implements PipeTransform {

  transform(
    description: string | null,
    maxLength: number = 120
  ): string {

    if (!description) {
      return 'No description available.';
    }

    const plainText = description.replace(/<[^>]*>/g, '').trim();

    if (plainText.length <= maxLength) {
      return plainText;
    }

    return plainText.substring(0, maxLength).trim() + '...';
  }
}