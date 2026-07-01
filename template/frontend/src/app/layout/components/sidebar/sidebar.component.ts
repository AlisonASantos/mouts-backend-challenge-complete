import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterModule, MatListModule, MatIconModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss'
})
export class SidebarComponent {
  readonly navItems: NavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Vendas', icon: 'point_of_sale', route: '/sales' },
    { label: 'Carrinhos', icon: 'shopping_cart', route: '/carts' },
    { label: 'Produtos', icon: 'inventory_2', route: '/products' },
    { label: 'Usuarios', icon: 'people', route: '/users' }
  ];
}
