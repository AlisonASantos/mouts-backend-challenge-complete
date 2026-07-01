import { Routes } from '@angular/router';

export const SALES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/sale-list/sale-list.component').then(m => m.SaleListComponent)
  },
  {
    path: 'new',
    loadComponent: () => import('./pages/sale-form/sale-form.component').then(m => m.SaleFormComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./pages/sale-detail/sale-detail.component').then(m => m.SaleDetailComponent)
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./pages/sale-form/sale-form.component').then(m => m.SaleFormComponent)
  }
];
