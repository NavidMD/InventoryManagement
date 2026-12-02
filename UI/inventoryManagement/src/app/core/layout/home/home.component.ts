import { Component } from '@angular/core';
import { NavbarComponent } from '../navbar/navbar.component';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { PageHeaderComponent } from '../page-header/page-header.component';
import { ProductCardComponent } from '../../../features/products/components/product-card/product-card.component';
import { NgScrollbar } from 'ngx-scrollbar';
import { ProductListComponent } from '../../../features/products/components/product-list/product-list.component';


@Component({
  selector: 'app-home',
  standalone: true,
  imports: [NavbarComponent, SidebarComponent, PageHeaderComponent, ProductCardComponent, NgScrollbar, ProductListComponent],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css'],
})
export class HomeComponent {}
