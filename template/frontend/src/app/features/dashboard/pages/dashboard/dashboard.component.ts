import { Component, OnInit, inject, ChangeDetectorRef, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../../../core/services/auth.service';
import { SalesService } from '../../../../core/services/sales.service';
import { ProductsService } from '../../../../core/services/products.service';
import { Sale } from '../../../../core/models/sale.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, MatCardModule, MatIconModule, MatButtonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly salesService = inject(SalesService);
  private readonly productsService = inject(ProductsService);
  private readonly cdr = inject(ChangeDetectorRef);

  userName = '';
  salesCount = 0;
  productsCount = 0;
  totalRevenue = 0;

  readonly isAdmin = computed(() => this.authService.currentUser()?.role === 'Admin');
  readonly isManager = computed(() => this.authService.currentUser()?.role === 'Manager');
  readonly isCustomer = computed(() => this.authService.currentUser()?.role === 'Customer');
  readonly isAdminOrManager = computed(() => this.isAdmin() || this.isManager());

  ngOnInit(): void {
    const user = this.authService.currentUser();
    this.userName = user?.name || user?.email || '';
    this.loadStats();
  }

  private loadStats(): void {
    if (this.isAdminOrManager()) {
      this.salesService.getAll().subscribe({
        next: (res) => {
          const sales: Sale[] = res.data?.dataList ?? [];
          this.salesCount = sales.length;
          this.totalRevenue = sales
            .filter(s => !s.isCancelled)
            .reduce((sum, s) => sum + (s.totalAmount || 0), 0);
          this.cdr.detectChanges();
        },
        error: () => {}
      });
    }

    this.productsService.getAll().subscribe({
      next: (res) => {
        this.productsCount = (res.data?.dataList ?? []).length;
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }
}
