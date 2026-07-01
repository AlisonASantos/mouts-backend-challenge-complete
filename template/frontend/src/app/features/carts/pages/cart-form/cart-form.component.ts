import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CartsService } from '../../../../core/services/carts.service';
import { CartStatus } from '../../../../core/models/cart.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-cart-form',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatSelectModule, MatSnackBarModule,
    MatProgressSpinnerModule, LoadingSpinnerComponent
  ],
  templateUrl: './cart-form.component.html',
  styleUrl: './cart-form.component.scss'
})
export class CartFormComponent implements OnInit {
  private readonly cartsService = inject(CartsService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly cdr = inject(ChangeDetectorRef);

  isEdit = false;
  cartId = '';
  loading = false;
  saving = false;

  companyId = '';
  branchId = '';
  productId = '';
  quantityOfProducts = 1;
  status: CartStatus = CartStatus.Created;

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEdit = true;
      this.cartId = id;
      this.loadCart(id);
    }
  }

  onSubmit(): void {
    if (!this.companyId || !this.branchId || !this.productId) return;

    this.saving = true;
    const payload = {
      companyId: this.companyId,
      branchId: this.branchId,
      productId: this.productId,
      quantityOfProducts: this.quantityOfProducts,
      status: this.status
    };

    const onSuccess = () => {
      this.snackBar.open(
        this.isEdit ? 'Carrinho atualizado!' : 'Carrinho criado!',
        'Fechar', { duration: 3000 }
      );
      this.router.navigate(['/carts']);
    };

    const onError = (err: any) => {
      this.saving = false;
      this.snackBar.open(
        err.error?.message || 'Erro ao salvar carrinho',
        'Fechar', { duration: 4000 }
      );
    };

    if (this.isEdit) {
      this.cartsService.update(this.cartId, payload).subscribe({ next: onSuccess, error: onError });
    } else {
      this.cartsService.create(payload).subscribe({ next: onSuccess, error: onError });
    }
  }

  goBack(): void {
    this.router.navigate(['/carts']);
  }

  private loadCart(id: string): void {
    this.loading = true;
    this.cartsService.getById(id).subscribe({
      next: (res) => {
        const cart = (res.data as any)?.data ?? res.data;
        if (cart) {
          this.companyId = cart.companyId;
          this.branchId = cart.branchId;
          this.productId = cart.productId;
          this.quantityOfProducts = cart.quantityOfProducts;
          this.status = cart.status;
        }
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar carrinho', 'Fechar', { duration: 3000 });
      }
    });
  }
}
