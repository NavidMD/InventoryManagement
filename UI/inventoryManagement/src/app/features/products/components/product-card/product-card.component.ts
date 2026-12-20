import { Component, CUSTOM_ELEMENTS_SCHEMA, Input, OnInit } from '@angular/core';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-product-card',
  standalone: true,
  imports: [],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  templateUrl: './product-card.component.html',
  styleUrl: './product-card.component.css',
})
export class ProductCardComponent {
  @Input('productData') productData!: Product;

  toPersianNumbers(value: string | number): string {
    return value
      .toString()
      .replace(/\d/g, (digit) =>
        String.fromCharCode(digit.charCodeAt(0) + 1728),
      );
  }

  formatPrice(price: number): string {
    return price.toLocaleString('fa-IR').replace(/٬/g, ',');
  }

}
