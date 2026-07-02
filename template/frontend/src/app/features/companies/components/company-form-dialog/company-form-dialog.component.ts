import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CompaniesService } from '../../../../core/services/companies.service';

@Component({
  selector: 'app-company-form-dialog',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatDialogModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatSnackBarModule, MatProgressSpinnerModule
  ],
  templateUrl: './company-form-dialog.component.html',
  styleUrl: './company-form-dialog.component.scss'
})
export class CompanyFormDialogComponent {
  private readonly companiesService = inject(CompaniesService);
  private readonly dialogRef = inject(MatDialogRef<CompanyFormDialogComponent>);
  private readonly snackBar = inject(MatSnackBar);
  readonly data = inject(MAT_DIALOG_DATA);

  saving = false;
  name = this.data?.name ?? '';
  cnpj = this.data?.cnpj ?? '';
  socialReason = this.data?.socialReason ?? '';

  get isEdit(): boolean {
    return !!this.data?.isEdit;
  }

  onSave(): void {
    this.saving = true;
    const payload = { name: this.name, cnpj: this.cnpj, socialReason: this.socialReason };

    const obs = this.isEdit
      ? this.companiesService.update(this.data.companyId, payload)
      : this.companiesService.create(payload);

    obs.subscribe({
      next: () => {
        this.snackBar.open(this.isEdit ? 'Empresa atualizada!' : 'Empresa criada!', 'Fechar', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: () => {
        this.saving = false;
        this.snackBar.open('Erro ao salvar empresa', 'Fechar', { duration: 3000 });
      }
    });
  }
}
