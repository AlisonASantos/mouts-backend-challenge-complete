import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { CartsService } from '../../../../core/services/carts.service';
import { Cart } from '../../../../core/models/cart.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { CartStatusPipe } from '../../../../shared/pipes/status.pipe';

@Component({
  selector: 'app-cart-list',
  standalone: true,
  imports: [
    CommonModule, RouterModule, MatCardModule, MatTableModule, MatButtonModule,
    MatIconModule, MatChipsModule, MatSnackBarModule, MatDialogModule,
    LoadingSpinnerComponent, CartStatusPipe
  ],
  templateUrl: './cart-list.component.html',
  styleUrl: './cart-list.component.scss'
})
export class CartListComponent implements OnInit {
  private readonly cartsService = inject(CartsService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly cdr = inject(ChangeDetectorRef);

  carts: Cart[] = [];
  loading = true;

  readonly displayedColumns = [
    'cartDate', 'product', 'quantityOfProducts', 'discount',
    'totalAmount', 'status', 'actions'
  ];

  ngOnInit(): void {
    this.loadCarts();
  }

  confirmDelete(cart: Cart): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Excluir Carrinho', message: 'Deseja excluir este carrinho?' }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.cartsService.delete(cart.id).subscribe({
          next: () => {
            this.snackBar.open('Carrinho excluido', 'Fechar', { duration: 3000 });
            this.loadCarts();
          },
          error: () => this.snackBar.open('Erro ao excluir', 'Fechar', { duration: 3000 })
        });
      }
    });
  }

  private loadCarts(): void {
    this.loading = true;
    this.cartsService.getAll().subscribe({
      next: (res) => {
        this.carts = res.data?.dataList ?? [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar carrinhos', 'Fechar', { duration: 3000 });
      }
    });
  }
}
