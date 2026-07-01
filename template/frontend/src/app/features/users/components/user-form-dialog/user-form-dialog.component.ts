import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { UsersService } from '../../../../core/services/users.service';
import { UserRole, UserStatus } from '../../../../core/models/user.model';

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

  username = '';
  email = '';
  password = '';
  phone = '';
  role: UserRole = UserRole.Customer;
  status: UserStatus = UserStatus.Active;
  saving = false;

  onCancel(): void {
    this.dialogRef.close(false);
  }

  onSave(): void {
    if (!this.username || !this.email || !this.password || !this.phone) {
      this.snackBar.open('Preencha todos os campos', 'Fechar', { duration: 3000 });
      return;
    }

    this.saving = true;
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
