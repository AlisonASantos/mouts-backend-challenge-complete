import { Routes } from '@angular/router';

export const CARTS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/cart-list/cart-list.component').then(m => m.CartListComponent)
  },
  {
    path: 'new',
    loadComponent: () => import('./pages/cart-form/cart-form.component').then(m => m.CartFormComponent)
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./pages/cart-form/cart-form.component').then(m => m.CartFormComponent)
  }
];
