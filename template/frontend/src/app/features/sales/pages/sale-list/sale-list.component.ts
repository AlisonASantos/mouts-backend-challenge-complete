import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { SalesService } from '../../../../core/services/sales.service';
import { Sale } from '../../../../core/models/sale.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-sale-list',
  standalone: true,
  imports: [
    CommonModule, RouterModule, MatTableModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatCardModule, MatSnackBarModule, MatDialogModule,
    MatTooltipModule, LoadingSpinnerComponent
  ],
  templateUrl: './sale-list.component.html',
  styleUrl: './sale-list.component.scss'
})
export class SaleListComponent implements OnInit {
  private readonly salesService = inject(SalesService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly cdr = inject(ChangeDetectorRef);

  sales: Sale[] = [];
  loading = true;

  readonly displayedColumns = [
    'saleNumber', 'saleDate', 'customerName', 'branchName',
    'totalAmount', 'status', 'actions'
  ];

  ngOnInit(): void {
    this.loadSales();
  }

  loadSales(): void {
    this.loading = true;
    this.salesService.getAll().subscribe({
      next: (res) => {
        this.sales = res.data?.dataList ?? [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar vendas', 'Fechar', { duration: 3000 });
      }
    });
  }

  confirmCancel(sale: Sale): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Cancelar Venda',
        message: `Deseja cancelar a venda ${sale.saleNumber}?`
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.salesService.delete(sale.id).subscribe({
          next: () => {
            this.snackBar.open('Venda cancelada com sucesso', 'Fechar', { duration: 3000 });
            this.loadSales();
          },
          error: () => this.snackBar.open('Erro ao cancelar venda', 'Fechar', { duration: 3000 })
        });
      }
    });
  }
}
