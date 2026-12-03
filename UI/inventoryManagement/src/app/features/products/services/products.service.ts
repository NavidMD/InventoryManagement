import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Product } from '../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductsService {
  httpClient = inject(HttpClient);
  router = inject(Router);
  private readonly baseUrl = environment.apiBaseUrl;
  constructor() { }

  //GET
  getAllProducts() : Observable<Product[]> {
    return this.httpClient.get<Product[]>(`${this.baseUrl}/api/products`)
  }
  //POST

  //PUT

  //DELETE


}
