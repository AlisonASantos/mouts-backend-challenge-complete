import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { BranchesService, Branch } from '../../../../core/services/branches.service';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { BranchFormDialogComponent } from '../../components/branch-form-dialog/branch-form-dialog.component';

@Component({
  selector: 'app-branch-list',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatTableModule, MatButtonModule, MatIconModule,
    MatDialogModule, MatSnackBarModule, LoadingSpinnerComponent
  ],
  templateUrl: './branch-list.component.html',
  styleUrl: './branch-list.component.scss'
})
export class BranchListComponent implements OnInit {
  private readonly branchesService = inject(BranchesService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly cdr = inject(ChangeDetectorRef);

  branches: Branch[] = [];
  loading = true;

  readonly displayedColumns = ['name', 'cnpj', 'city', 'state', 'actions'];

  ngOnInit(): void {
    this.loadBranches();
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(BranchFormDialogComponent, {
      width: '500px',
      data: { isEdit: false }
    });
    dialogRef.afterClosed().subscribe(created => {
      if (created) this.loadBranches();
    });
  }

  openEditDialog(branch: Branch): void {
    const dialogRef = this.dialog.open(BranchFormDialogComponent, {
      width: '500px',
      data: {
        isEdit: true,
        branchId: branch.id,
        name: branch.name,
        address: branch.address,
        city: branch.city,
        state: branch.state,
        cnpj: branch.cnpj,
        companyId: branch.companyId
      }
    });
    dialogRef.afterClosed().subscribe(updated => {
      if (updated) this.loadBranches();
    });
  }

  deleteBranch(branch: Branch): void {
    if (!confirm(`Deseja excluir a filial "${branch.name}"?`)) return;

    this.branchesService.delete(branch.id).subscribe({
      next: () => {
        this.snackBar.open('Filial excluida', 'Fechar', { duration: 3000 });
        this.loadBranches();
      },
      error: () => {
        this.snackBar.open('Erro ao excluir filial', 'Fechar', { duration: 3000 });
      }
    });
  }

  private loadBranches(): void {
    this.loading = true;
    this.branchesService.getAll().subscribe({
      next: (res) => {
        this.branches = res.data?.dataList ?? [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open('Erro ao carregar filiais', 'Fechar', { duration: 3000 });
      }
    });
  }
}
