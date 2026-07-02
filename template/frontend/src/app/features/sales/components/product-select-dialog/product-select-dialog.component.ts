import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FormsModule } from '@angular/forms';
import { ProductsService } from '../../../../core/services/products.service';
import { Product } from '../../../../core/models/product.model';

@Component({
  selector: 'app-product-select-dialog',
  standalone: true,
  imports: [
    CommonModule, MatDialogModule, MatTableModule, MatButtonModule,
    MatIconModule, MatInputModule, MatFormFieldModule, MatProgressSpinnerModule,
    FormsModule
  ],
  templateUrl: './product-select-dialog.component.html',
  styleUrl: './product-select-dialog.component.scss'
})
export class ProductSelectDialogComponent implements OnInit {
  private readonly productsService = inject(ProductsService);
  private readonly dialogRef = inject(MatDialogRef<ProductSelectDialogComponent>);
  private readonly cdr = inject(ChangeDetectorRef);

  products: Product[] = [];
  filteredProducts: Product[] = [];
  loading = true;
  searchTerm = '';

  ngOnInit(): void {
    this.loadProducts();
  }

  filterProducts(): void {
    const term = this.searchTerm.toLowerCase();
    this.filteredProducts = this.products.filter(p =>
      p.title.toLowerCase().includes(term) ||
      p.category?.toLowerCase().includes(term)
    );
  }

  selectProduct(product: Product): void {
    this.dialogRef.close(product);
  }

  cancel(): void {
    this.dialogRef.close(null);
  }

  private loadProducts(): void {
    this.productsService.getAll().subscribe({
      next: (res) => {
        const allProducts = res.data?.dataList ?? [];
        this.products = allProducts.filter(p => p.isActive);
        this.filteredProducts = [...this.products];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }
}
