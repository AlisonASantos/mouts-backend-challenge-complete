import { Component, OnInit, inject, ChangeDetectorRef, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ProductsService } from '../../../../core/services/products.service';
import { Product } from '../../../../core/models/product.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ProductFormDialogComponent } from '../../components/product-form-dialog/product-form-dialog.component';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatDialogModule, MatSnackBarModule, MatTooltipModule, LoadingSpinnerComponent
  ],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss'
})
export class ProductListComponent implements OnInit {
  private readonly productsService = inject(ProductsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly authService = inject(AuthService);

  readonly isAdmin = computed(() => {
    const role = this.authService.currentUser()?.role;
    return role === 'Admin' || role === 'Manager';
  });

  products: Product[] = [];
  loading = true;

  get displayedColumns(): string[] {
    return this.isAdmin()
      ? ['title', 'category', 'price', 'description', 'status', 'actions']
      : ['title', 'category', 'price', 'description', 'status'];
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(ProductFormDialogComponent, {
      width: '500px',
      data: { isEdit: false }
    });
    dialogRef.afterClosed().subscribe(created => {
      if (created) this.loadProducts();
    });
  }

  openEditDialog(product: Product): void {
    const dialogRef = this.dialog.open(ProductFormDialogComponent, {
      width: '500px',
      data: {
        isEdit: true,
        productId: product.id,
        title: product.title,
        description: product.description,
        price: product.price,
        isActive: product.isActive
      }
    });
    dialogRef.afterClosed().subscribe(updated => {
      if (updated) this.loadProducts();
    });
  }

  deactivateProduct(product: Product): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Desativar Produto', message: `Deseja desativar o produto "${product.title}"?` }
    });
    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.productsService.update(product.id, {
          title: product.title,
          description: product.description,
          price: product.price,
          isActive: false
        }).subscribe({
          next: () => {
            this.snackBar.open('Produto desativado!', 'Fechar', { duration: 3000 });
            this.loadProducts();
          },
          error: () => this.snackBar.open('Erro ao desativar produto', 'Fechar', { duration: 3000 })
        });
      }
    });
  }

  activateProduct(product: Product): void {
    this.productsService.update(product.id, {
      title: product.title,
      description: product.description,
      price: product.price,
      isActive: true
    }).subscribe({
      next: () => {
        this.snackBar.open('Produto ativado!', 'Fechar', { duration: 3000 });
        this.loadProducts();
      },
      error: () => this.snackBar.open('Erro ao ativar produto', 'Fechar', { duration: 3000 })
    });
  }

  private loadProducts(): void {
    this.loading = true;
    this.productsService.getAll().subscribe({
      next: (res) => {
        const allProducts = res.data?.dataList ?? [];
        this.products = this.isAdmin() ? allProducts : allProducts.filter(p => p.isActive);
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar produtos', 'Fechar', { duration: 3000 });
      }
    });
  }
}
