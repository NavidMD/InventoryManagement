import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'priceFormatter',
  standalone: true,
})
export class PriceFormatterPipe implements PipeTransform {
  transform(value: number, ...args: unknown[]): string {
    return value.toLocaleString('fa-IR').replace(/٬/g, ',')
  }
}
