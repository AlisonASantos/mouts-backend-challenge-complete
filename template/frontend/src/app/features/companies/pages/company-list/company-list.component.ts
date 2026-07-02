import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CompaniesService, Company } from '../../../../core/services/companies.service';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { CompanyFormDialogComponent } from '../../components/company-form-dialog/company-form-dialog.component';

@Component({
  selector: 'app-company-list',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatDialogModule, MatSnackBarModule, LoadingSpinnerComponent
  ],
  templateUrl: './company-list.component.html',
  styleUrl: './company-list.component.scss'
})
export class CompanyListComponent implements OnInit {
  private readonly companiesService = inject(CompaniesService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly cdr = inject(ChangeDetectorRef);

  companies: Company[] = [];
  loading = true;

  readonly displayedColumns = ['name', 'cnpj', 'socialReason', 'actions'];

  ngOnInit(): void {
    this.loadCompanies();
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(CompanyFormDialogComponent, {
      width: '500px',
      data: { isEdit: false }
    });
    dialogRef.afterClosed().subscribe(created => {
      if (created) this.loadCompanies();
    });
  }

  openEditDialog(company: Company): void {
    const dialogRef = this.dialog.open(CompanyFormDialogComponent, {
      width: '500px',
      data: {
        isEdit: true,
        companyId: company.id,
        name: company.name,
        cnpj: company.cnpj,
        socialReason: company.socialReason
      }
    });
    dialogRef.afterClosed().subscribe(updated => {
      if (updated) this.loadCompanies();
    });
  }

  deleteCompany(company: Company): void {
    if (!confirm(`Deseja excluir a empresa "${company.name}"?`)) return;

    this.companiesService.delete(company.id).subscribe({
      next: () => {
        this.snackBar.open('Empresa excluida', 'Fechar', { duration: 3000 });
        this.loadCompanies();
      },
      error: () => {
        this.snackBar.open('Erro ao excluir empresa', 'Fechar', { duration: 3000 });
      }
    });
  }

  private loadCompanies(): void {
    this.loading = true;
    this.companiesService.getAll().subscribe({
      next: (res) => {
        this.companies = res.data?.dataList ?? [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar empresas', 'Fechar', { duration: 3000 });
      }
    });
  }
}
