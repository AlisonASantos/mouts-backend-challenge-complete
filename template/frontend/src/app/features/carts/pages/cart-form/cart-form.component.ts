import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { CartsService } from '../../../../core/services/carts.service';
import { CompaniesService, Company } from '../../../../core/services/companies.service';
import { BranchesService, Branch } from '../../../../core/services/branches.service';
import { Product } from '../../../../core/models/product.model';
import { CartStatus } from '../../../../core/models/cart.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ProductSelectDialogComponent } from '../../../sales/components/product-select-dialog/product-select-dialog.component';

@Component({
  selector: 'app-cart-form',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatSelectModule, MatSnackBarModule,
    MatProgressSpinnerModule, MatDialogModule, LoadingSpinnerComponent
  ],
  templateUrl: './cart-form.component.html',
  styleUrl: './cart-form.component.scss'
})
export class CartFormComponent implements OnInit {
  private readonly cartsService = inject(CartsService);
  private readonly companiesService = inject(CompaniesService);
  private readonly branchesService = inject(BranchesService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly cdr = inject(ChangeDetectorRef);

  loading = false;
  saving = false;

  companyId = '';
  branchId = '';
  productId = '';
  productName = '';
  quantityOfProducts = 1;

  companies: Company[] = [];
  branches: Branch[] = [];

  ngOnInit(): void {
    this.loadCompanies();
    this.loadBranches();
  }

  openProductDialog(): void {
    const dialogRef = this.dialog.open(ProductSelectDialogComponent, {
      width: '600px',
      maxHeight: '80vh'
    });

    dialogRef.afterClosed().subscribe((product: Product | null) => {
      if (product) {
        this.productId = product.id;
        this.productName = product.title;
        this.cdr.detectChanges();
      }
    });
  }

  onSubmit(): void {
    if (!this.companyId || !this.branchId || !this.productId) return;

    this.saving = true;
    this.cartsService.create({
      companyId: this.companyId,
      branchId: this.branchId,
      productId: this.productId,
      quantityOfProducts: this.quantityOfProducts,
      status: CartStatus.Created
    }).subscribe({
      next: () => {
        this.snackBar.open('Pedido criado com sucesso!', 'Fechar', { duration: 3000 });
        this.router.navigate(['/carts']);
      },
      error: (err) => {
        this.saving = false;
        this.cdr.detectChanges();
        this.snackBar.open(
          err.error?.message || 'Erro ao criar pedido',
          'Fechar', { duration: 4000 }
        );
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/carts']);
  }

  private loadCompanies(): void {
    this.companiesService.getAll().subscribe({
      next: (res) => {
        this.companies = res.data?.dataList ?? [];
        this.cdr.detectChanges();
      },
      error: () => {
        this.companies = [];
        this.cdr.detectChanges();
      }
    });
  }

  private loadBranches(): void {
    this.branchesService.getAll().subscribe({
      next: (res) => {
        this.branches = res.data?.dataList ?? [];
        this.cdr.detectChanges();
      },
      error: () => {
        this.branches = [];
        this.cdr.detectChanges();
      }
    });
  }
}
