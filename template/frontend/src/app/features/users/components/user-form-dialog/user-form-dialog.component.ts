import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { UsersService } from '../../../../core/services/users.service';
import { UserRole, UserStatus } from '../../../../core/models/user.model';

export interface UserFormDialogData {
  isEdit: boolean;
  userId?: string;
  username?: string;
  email?: string;
  phone?: string;
  role?: UserRole;
  status?: UserStatus;
}

@Component({
  selector: 'app-user-form-dialog',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatDialogModule, MatFormFieldModule,
    MatInputModule, MatSelectModule, MatButtonModule, MatSnackBarModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './user-form-dialog.component.html',
  styleUrl: './user-form-dialog.component.scss'
})
export class UserFormDialogComponent {
  private readonly dialogRef = inject(MatDialogRef<UserFormDialogComponent>);
  private readonly usersService = inject(UsersService);
  private readonly snackBar = inject(MatSnackBar);
  readonly data = inject<UserFormDialogData>(MAT_DIALOG_DATA, { optional: true });

  isEdit = this.data?.isEdit ?? false;
  username = this.data?.username || '';
  email = this.data?.email || '';
  password = '';
  phone = this.data?.phone || '';
  role: UserRole = this.data?.role ?? UserRole.Customer;
  status: UserStatus = this.data?.status ?? UserStatus.Active;
  saving = false;

  onCancel(): void {
    this.dialogRef.close(false);
  }

  onSave(): void {
    if (!this.username || !this.email || !this.phone) {
      this.snackBar.open('Preencha todos os campos', 'Fechar', { duration: 3000 });
      return;
    }

    if (!this.isEdit && !this.password) {
      this.snackBar.open('Preencha a senha', 'Fechar', { duration: 3000 });
      return;
    }

    this.saving = true;

    if (this.isEdit) {
      this.usersService.update(this.data!.userId!, {
        username: this.username,
        email: this.email,
        phone: this.phone,
        role: this.role,
        status: this.status
      }).subscribe({
        next: () => {
          this.snackBar.open('Usuario atualizado com sucesso!', 'Fechar', { duration: 3000 });
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.saving = false;
          this.snackBar.open(
            err.error?.message || 'Erro ao atualizar usuario',
            'Fechar', { duration: 4000 }
          );
        }
      });
    } else {
      this.usersService.create({
        username: this.username,
        email: this.email,
        password: this.password,
        phone: this.phone,
        role: this.role,
        status: this.status
      }).subscribe({
        next: () => {
          this.snackBar.open('Usuario criado com sucesso!', 'Fechar', { duration: 3000 });
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.saving = false;
          this.snackBar.open(
            err.error?.message || 'Erro ao criar usuario',
            'Fechar', { duration: 4000 }
          );
        }
      });
    }
  }
}
