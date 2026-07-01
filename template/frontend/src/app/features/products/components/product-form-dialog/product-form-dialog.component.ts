import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ProductsService } from '../../../../core/services/products.service';

export interface ProductFormDialogData {
  isEdit: boolean;
  productId?: string;
  title?: string;
  description?: string;
  price?: number;
}

@Component({
  selector: 'app-product-form-dialog',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatDialogModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatSnackBarModule, MatProgressSpinnerModule
  ],
  templateUrl: './product-form-dialog.component.html',
  styleUrl: './product-form-dialog.component.scss'
})
export class ProductFormDialogComponent {
  private readonly dialogRef = inject(MatDialogRef<ProductFormDialogComponent>);
  private readonly productsService = inject(ProductsService);
  private readonly snackBar = inject(MatSnackBar);
  readonly data = inject<ProductFormDialogData>(MAT_DIALOG_DATA);

  title = this.data.title || '';
  description = this.data.description || '';
  price = this.data.price || 0;
  saving = false;

  onCancel(): void {
    this.dialogRef.close(false);
  }

  onSave(): void {
    if (!this.title || !this.description || this.price <= 0) {
      this.snackBar.open('Preencha todos os campos', 'Fechar', { duration: 3000 });
      return;
    }

    this.saving = true;
    const payload = { title: this.title, description: this.description, price: this.price };

    const obs = this.data.isEdit
      ? this.productsService.update(payload)
      : this.productsService.create(payload);

    obs.subscribe({
      next: () => {
        this.snackBar.open(
          this.data.isEdit ? 'Produto atualizado!' : 'Produto criado!',
          'Fechar', { duration: 3000 }
        );
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.saving = false;
        this.snackBar.open(
          err.error?.message || 'Erro ao salvar produto',
          'Fechar', { duration: 4000 }
        );
      }
    });
  }
}
