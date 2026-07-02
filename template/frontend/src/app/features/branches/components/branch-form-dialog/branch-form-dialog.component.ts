import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { BranchesService } from '../../../../core/services/branches.service';
import { CompaniesService, Company } from '../../../../core/services/companies.service';

@Component({
  selector: 'app-branch-form-dialog',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatDialogModule, MatFormFieldModule,
    MatInputModule, MatSelectModule, MatButtonModule, MatSnackBarModule, MatProgressSpinnerModule
  ],
  templateUrl: './branch-form-dialog.component.html',
  styleUrl: './branch-form-dialog.component.scss'
})
export class BranchFormDialogComponent implements OnInit {
  private readonly branchesService = inject(BranchesService);
  private readonly companiesService = inject(CompaniesService);
  private readonly dialogRef = inject(MatDialogRef<BranchFormDialogComponent>);
  private readonly snackBar = inject(MatSnackBar);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly data = inject(MAT_DIALOG_DATA);

  saving = false;
  companies: Company[] = [];
  name = this.data?.name ?? '';
  address = this.data?.address ?? '';
  city = this.data?.city ?? '';
  state = this.data?.state ?? '';
  cnpj = this.data?.cnpj ?? '';
  companyId = this.data?.companyId ?? '';

  get isEdit(): boolean {
    return !!this.data?.isEdit;
  }

  ngOnInit(): void {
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

  onSave(): void {
    this.saving = true;
    const payload = {
      name: this.name,
      address: this.address,
      city: this.city,
      state: this.state,
      cnpj: this.cnpj,
      companyId: this.companyId
    };

    const obs = this.isEdit
      ? this.branchesService.update(this.data.branchId, payload)
      : this.branchesService.create(payload);

    obs.subscribe({
      next: () => {
        this.snackBar.open(this.isEdit ? 'Filial atualizada!' : 'Filial criada!', 'Fechar', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: () => {
        this.saving = false;
        this.snackBar.open('Erro ao salvar filial', 'Fechar', { duration: 3000 });
      }
    });
  }
}
