import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { Router } from '@angular/router';
import { map, Observable } from 'rxjs';
import { Product } from '../models/product.model';

@Injectable({
  providedIn: 'root',
})
export class ProductsService {
  httpClient = inject(HttpClient);
  router = inject(Router);
  private readonly baseUrl = environment.apiBaseUrl;
  constructor() {}

  //GET
  getAllProducts(): Observable<Product[]> {
    return this.httpClient.get<Product[]>(`${this.baseUrl}/api/products`).pipe(
      map((products) =>
        products.map((product) => ({
          ...product,
          images: product.images
            .map((image) => ({
              ...image,
              imageUrl: `${this.baseUrl}${image.imageUrl}`,
            }))
            .sort((a, b) => a.displayOrder - b.displayOrder),
        })),
      ),
    );
  }
  //POST

  //PUT

  //DELETE
}
