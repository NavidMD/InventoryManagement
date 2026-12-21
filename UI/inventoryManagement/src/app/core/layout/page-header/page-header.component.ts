import { Component, inject } from '@angular/core';
import { ProductsService } from '../../../features/products/services/products.service';
import { PriceFormatterPipe } from '../../../shared/pipes/price-formatter.pipe';
import { PersianNumberFormatterPipe } from '../../../shared/pipes/persian-number-formatter.pipe';

@Component({
  selector: 'app-page-header',
  standalone: true,
  imports: [PriceFormatterPipe, PersianNumberFormatterPipe],
  templateUrl: './page-header.component.html',
  styleUrl: './page-header.component.css'
})
export class PageHeaderComponent {
  productService = inject(ProductsService);
  products = this.productService.products;

  get totalStorageBalance() {
    return this.products()?.reduce((total, p) => total + p.storageBalance, 0) ?? 0
  }

  get totalStorageValue() {
    return this.products()?.reduce((total, p) => total + (p.storageBalance * p.unitPrice), 0) ?? 0;
  }
}
