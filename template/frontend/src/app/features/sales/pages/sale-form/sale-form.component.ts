import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { SalesService } from '../../../../core/services/sales.service';
import { ProductsService } from '../../../../core/services/products.service';
import { UsersService } from '../../../../core/services/users.service';
import { BranchesService, Branch } from '../../../../core/services/branches.service';
import { CompaniesService, Company } from '../../../../core/services/companies.service';
import { AuthService } from '../../../../core/services/auth.service';
import { CreateSaleItemRequest } from '../../../../core/models/sale.model';
import { Product } from '../../../../core/models/product.model';
import { User } from '../../../../core/models/user.model';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { ProductSelectDialogComponent } from '../../components/product-select-dialog/product-select-dialog.component';



@Component({
  selector: 'app-sale-form',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatButtonModule, MatIconModule, MatDatepickerModule,
    MatNativeDateModule, MatSnackBarModule, MatDividerModule, MatProgressSpinnerModule,
    MatDialogModule, MatTooltipModule, LoadingSpinnerComponent
  ],
  templateUrl: './sale-form.component.html',
  styleUrl: './sale-form.component.scss'
})
export class SaleFormComponent implements OnInit {
  private readonly salesService = inject(SalesService);
  private readonly productsService = inject(ProductsService);
  private readonly usersService = inject(UsersService);
  private readonly branchesService = inject(BranchesService);
  private readonly companiesService = inject(CompaniesService);
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly cdr = inject(ChangeDetectorRef);

  isEdit = false;
  saleId = '';
  loading = false;
  saving = false;

  saleDate: Date = new Date();
  customerId = '';
  customerName = '';
  branchId = '';
  branchName = '';
  companyId = '';
  companyName = '';
  items: CreateSaleItemRequest[] = [];

  customers: User[] = [];
  branches: Branch[] = [];
  companies: Company[] = [];
  isAdminOrManager = false;
  customerDisabled = false;

  ngOnInit(): void {
    const currentUser = this.authService.currentUser();
    this.isAdminOrManager = currentUser?.role === 'Admin' || currentUser?.role === 'Manager';

    if (this.isAdminOrManager) {
      this.loadCustomers();
    } else if (currentUser) {
      this.customerId = currentUser.id;
      this.customerName = currentUser.name;
      this.customerDisabled = true;
    }

    this.loadBranches();
    this.loadCompanies();

    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEdit = true;
      this.saleId = id;
      this.loadSale(id);
    }
  }

  onCustomerChange(userId: string): void {
    const user = this.customers.find(u => u.id === userId);
    if (user) {
      this.customerId = user.id;
      this.customerName = user.username;
    }
  }

  onBranchChange(branchId: string): void {
    const branch = this.branches.find(b => b.id === branchId);
    if (branch) {
      this.branchId = branch.id;
      this.branchName = branch.name;
    }
  }

  onCompanyChange(companyId: string): void {
    const company = this.companies.find(c => c.id === companyId);
    if (company) {
      this.companyId = company.id;
      this.companyName = company.name;
    }
  }

  openProductDialog(): void {
    const dialogRef = this.dialog.open(ProductSelectDialogComponent, {
      width: '600px',
      maxHeight: '80vh'
    });

    dialogRef.afterClosed().subscribe((product: Product | null) => {
      if (product) {
        const existingItem = this.items.find(i => i.productId === product.id);
        if (existingItem) {
          existingItem.quantity += 1;
        } else {
          this.items.push({
            productId: product.id,
            productName: product.title,
            quantity: 1,
            unitPrice: product.price
          });
        }
        this.cdr.detectChanges();
      }
    });
  }

  removeItem(index: number): void {
    this.items.splice(index, 1);
  }

  getDiscount(quantity: number): number {
    if (quantity >= 10 && quantity <= 20) return 20;
    if (quantity >= 4) return 10;
    return 0;
  }

  getItemTotal(item: CreateSaleItemRequest): number {
    const subtotal = item.quantity * item.unitPrice;
    const discount = this.getDiscount(item.quantity) / 100;
    return subtotal - subtotal * discount;
  }

  getTotal(): number {
    return this.items.reduce((sum, item) => sum + this.getItemTotal(item), 0);
  }

  onSubmit(): void {
    if (this.items.length === 0) {
      this.snackBar.open('Adicione pelo menos um produto', 'Fechar', { duration: 3000 });
      return;
    }

    this.saving = true;
    const payload = {
      saleNumber: '',
      saleDate: this.saleDate.toISOString(),
      customerId: this.customerId,
      customerName: this.customerName,
      companyId: this.companyId,
      branchId: this.branchId,
      branchName: this.branchName,
      items: this.items
    };

    const onSuccess = () => {
      this.snackBar.open(
        this.isEdit ? 'Venda atualizada!' : 'Venda criada!',
        'Fechar', { duration: 3000 }
      );
      this.router.navigate(['/sales']);
    };

    const onError = (err: any) => {
      this.saving = false;
      this.cdr.detectChanges();
      this.snackBar.open(
        err.error?.message || 'Erro ao salvar venda',
        'Fechar', { duration: 4000 }
      );
    };

    if (this.isEdit) {
      this.salesService.update(this.saleId, payload).subscribe({ next: onSuccess, error: onError });
    } else {
      this.salesService.create(payload).subscribe({ next: onSuccess, error: onError });
    }
  }

  goBack(): void {
    this.router.navigate(['/sales']);
  }

  private loadCustomers(): void {
    this.usersService.getAll().subscribe({
      next: (res) => {
        const allUsers = res.data?.dataList ?? [];
        this.customers = allUsers.filter(u => String(u.role) === 'Customer' || Number(u.role) === 1);
        this.cdr.detectChanges();
      },
      error: () => {
        this.customers = [];
        this.cdr.detectChanges();
      }
    });
  }

  private loadBranches(): void {
    this.branchesService.getAll().subscribe({
      next: (res) => {
        this.branches = res.data?.dataList ?? [];
        this.cdr.detectChanges();
      },
      error: () => {
        this.branches = [];
        this.cdr.detectChanges();
      }
    });
  }

  private loadCompanies(): void {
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

  private loadSale(id: string): void {
    this.loading = true;
    this.salesService.getById(id).subscribe({
      next: (res) => {
        const sale = res.data?.data ?? res.data;
        if (sale) {
          this.saleDate = new Date(sale.saleDate);
          this.customerId = sale.customerId;
          this.customerName = sale.customerName;
          this.branchId = sale.branchId;
          this.branchName = sale.branchName;
          this.items = (sale.items || []).map((i: any) => ({
            productId: i.productId,
            productName: i.productName,
            quantity: i.quantity,
            unitPrice: i.unitPrice
          }));
        }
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
