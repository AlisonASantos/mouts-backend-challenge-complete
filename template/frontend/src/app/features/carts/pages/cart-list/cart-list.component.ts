import { Component, OnInit, inject, ChangeDetectorRef, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { CartsService } from '../../../../core/services/carts.service';
import { AuthService } from '../../../../core/services/auth.service';
import { Cart, CartStatus } from '../../../../core/models/cart.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { CartStatusPipe } from '../../../../shared/pipes/status.pipe';

@Component({
  selector: 'app-cart-list',
  standalone: true,
  imports: [
    CommonModule, RouterModule, MatCardModule, MatTableModule, MatButtonModule,
    MatIconModule, MatChipsModule, MatSnackBarModule, MatDialogModule,
    MatTooltipModule, LoadingSpinnerComponent, CartStatusPipe
  ],
  templateUrl: './cart-list.component.html',
  styleUrl: './cart-list.component.scss'
})
export class CartListComponent implements OnInit {
  private readonly cartsService = inject(CartsService);
  private readonly authService = inject(AuthService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly isCustomer = computed(() => this.authService.currentUser()?.role === 'Customer');

  carts: Cart[] = [];
  loading = true;

  readonly displayedColumns = [
    'cartDate', 'quantityOfProducts', 'discount',
    'originalTotalValue', 'totalAmount', 'status', 'actions'
  ];

  ngOnInit(): void {
    this.loadCarts();
  }

  confirmCart(cart: Cart): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Confirmar Pedido', message: 'Deseja confirmar este pedido?' }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.cartsService.update(cart.id, {
          companyId: cart.companyId,
          branchId: cart.branchId,
          productId: cart.productId,
          quantityOfProducts: cart.quantityOfProducts,
          status: CartStatus.Confirm
        }).subscribe({
          next: () => {
            this.snackBar.open('Pedido confirmado!', 'Fechar', { duration: 3000 });
            this.loadCarts();
          },
          error: () => this.snackBar.open('Erro ao confirmar pedido', 'Fechar', { duration: 3000 })
        });
      }
    });
  }

  cancelCart(cart: Cart): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Cancelar Pedido', message: 'Deseja cancelar este pedido?' }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.cartsService.update(cart.id, {
          companyId: cart.companyId,
          branchId: cart.branchId,
          productId: cart.productId,
          quantityOfProducts: cart.quantityOfProducts,
          status: CartStatus.Cancelled
        }).subscribe({
          next: () => {
            this.snackBar.open('Pedido cancelado!', 'Fechar', { duration: 3000 });
            this.loadCarts();
          },
          error: () => this.snackBar.open('Erro ao cancelar pedido', 'Fechar', { duration: 3000 })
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
        this.snackBar.open('Erro ao carregar pedidos', 'Fechar', { duration: 3000 });
      }
    });
  }
}
