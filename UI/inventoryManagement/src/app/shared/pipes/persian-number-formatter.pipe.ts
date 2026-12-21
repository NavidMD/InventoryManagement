import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'persianNumberFormatter',
  standalone: true,
})
export class PersianNumberFormatterPipe implements PipeTransform {
  transform(value: number | string, ...args: unknown[]): string {
    return value
      .toString()
      .replace(/\d/g, (digit) =>
        String.fromCharCode(digit.charCodeAt(0) + 1728),
      );
  }
}
