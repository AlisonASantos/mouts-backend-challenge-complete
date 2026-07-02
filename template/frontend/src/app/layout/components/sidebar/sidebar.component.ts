import { Component, inject, computed } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../core/services/auth.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
  roles?: string[];
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterModule, MatListModule, MatIconModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss'
})
export class SidebarComponent {
  private readonly authService = inject(AuthService);

  private readonly allNavItems: NavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Vendas', icon: 'point_of_sale', route: '/sales', roles: ['Admin', 'Manager'] },
    { label: 'Pedidos', icon: 'shopping_cart', route: '/carts', roles: ['Customer'] },
    { label: 'Produtos', icon: 'inventory_2', route: '/products' },
    { label: 'Empresas', icon: 'business', route: '/companies', roles: ['Admin'] },
    { label: 'Filiais', icon: 'store', route: '/branches', roles: ['Admin'] },
    { label: 'Usuarios', icon: 'people', route: '/users', roles: ['Admin'] }
  ];

  readonly navItems = computed(() => {
    const user = this.authService.currentUser();
    const role = user?.role || '';
    return this.allNavItems.filter(item => {
      if (item.roles && !item.roles.includes(role)) return false;
      return true;
    });
  });
}
