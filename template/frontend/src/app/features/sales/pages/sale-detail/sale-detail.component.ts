import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { SalesService } from '../../../../core/services/sales.service';
import { Sale, SaleItem } from '../../../../core/models/sale.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-sale-detail',
  standalone: true,
  imports: [
    CommonModule, RouterModule, MatCardModule, MatButtonModule, MatIconModule,
    MatTableModule, MatChipsModule, MatSnackBarModule, MatDialogModule,
    MatDividerModule, MatTooltipModule, LoadingSpinnerComponent
  ],
  templateUrl: './sale-detail.component.html',
  styleUrl: './sale-detail.component.scss'
})
export class SaleDetailComponent implements OnInit {
  private readonly salesService = inject(SalesService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly cdr = inject(ChangeDetectorRef);

  sale: Sale | null = null;
  loading = true;

  readonly itemColumns = [
    'productName', 'quantity', 'unitPrice', 'discount', 'totalAmount', 'status', 'actions'
  ];

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.loadSale(id);
  }

  cancelItem(item: SaleItem): void {
    if (!this.sale) return;

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Cancelar Item',
        message: `Deseja cancelar o item "${item.productName}"?`
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed && this.sale) {
        this.salesService.cancelItem(this.sale.id, item.id).subscribe({
          next: () => {
            this.snackBar.open('Item cancelado', 'Fechar', { duration: 3000 });
            this.loadSale(this.sale!.id);
          },
          error: () => this.snackBar.open('Erro ao cancelar item', 'Fechar', { duration: 3000 })
        });
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/sales']);
  }

  private loadSale(id: string): void {
    this.salesService.getById(id).subscribe({
      next: (res) => {
        this.sale = res.data?.data ?? res.data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar venda', 'Fechar', { duration: 3000 });
      }
    });
  }
}
