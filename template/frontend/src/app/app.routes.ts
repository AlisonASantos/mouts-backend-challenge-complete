import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard, adminManagerGuard } from './core/guards/admin.guard';
import { customerGuard } from './core/guards/customer.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.AUTH_ROUTES)
  },
  {
    path: 'register',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.REGISTER_ROUTES)
  },
  {
    path: '',
    loadComponent: () => import('./layout/containers/main-layout/main-layout.component').then(m => m.MainLayoutComponent),
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadChildren: () => import('./features/dashboard/dashboard.routes').then(m => m.DASHBOARD_ROUTES)
      },
      {
        path: 'sales',
        canActivate: [adminManagerGuard],
        loadChildren: () => import('./features/sales/sales.routes').then(m => m.SALES_ROUTES)
      },
      {
        path: 'carts',
        canActivate: [customerGuard],
        loadChildren: () => import('./features/carts/carts.routes').then(m => m.CARTS_ROUTES)
      },
      {
        path: 'products',
        loadChildren: () => import('./features/products/products.routes').then(m => m.PRODUCTS_ROUTES)
      },
      {
        path: 'users',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/users/users.routes').then(m => m.USERS_ROUTES)
      },
      {
        path: 'companies',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/companies/companies.routes').then(m => m.COMPANIES_ROUTES)
      },
      {
        path: 'branches',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/branches/branches.routes').then(m => m.BRANCHES_ROUTES)
      },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
    ]
  },
  { path: '**', redirectTo: 'login' }
];
