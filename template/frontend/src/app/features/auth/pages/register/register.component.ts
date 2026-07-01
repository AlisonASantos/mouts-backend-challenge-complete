import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { UsersService } from '../../../../core/services/users.service';
import { UserRole, UserStatus } from '../../../../core/models/user.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule, FormsModule, RouterModule, MatCardModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatIconModule, MatSelectModule,
    MatProgressSpinnerModule, MatSnackBarModule
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly usersService = inject(UsersService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly cdr = inject(ChangeDetectorRef);

  username = '';
  email = '';
  password = '';
  phone = '';
  role: UserRole = UserRole.Customer;
  loading = false;
  hidePassword = true;

  onSubmit(): void {
    if (!this.username || !this.email || !this.password || !this.phone) return;

    this.loading = true;
    this.usersService.create({
      username: this.username,
      email: this.email,
      password: this.password,
      phone: this.phone,
      role: this.role,
      status: UserStatus.Active
    }).subscribe({
      next: () => {
        this.snackBar.open('Conta criada com sucesso! Faca login.', 'Fechar', { duration: 4000 });
        this.router.navigate(['/login']);
      },
      error: (err) => {
        this.loading = false;
        this.cdr.detectChanges();
        this.snackBar.open(
          err.error?.message || 'Erro ao criar conta',
          'Fechar', { duration: 4000 }
        );
      }
    });
  }
}
