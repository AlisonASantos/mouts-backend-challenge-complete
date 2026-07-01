import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'userStatus', standalone: true })
export class UserStatusPipe implements PipeTransform {
  private readonly statuses: Record<number, string> = {
    0: 'Desconhecido',
    1: 'Ativo',
    2: 'Inativo',
    3: 'Suspenso'
  };

  transform(value: number): string {
    return this.statuses[value] ?? 'Desconhecido';
  }
}

@Pipe({ name: 'userRole', standalone: true })
export class UserRolePipe implements PipeTransform {
  private readonly roles: Record<number, string> = {
    0: 'Nenhum',
    1: 'Cliente',
    2: 'Gerente',
    3: 'Admin'
  };

  transform(value: number): string {
    return this.roles[value] ?? 'Desconhecido';
  }
}

@Pipe({ name: 'cartStatus', standalone: true })
export class CartStatusPipe implements PipeTransform {
  private readonly statuses: Record<number, string> = {
    0: 'Desconhecido',
    1: 'Criado',
    2: 'Confirmado',
    3: 'Cancelado'
  };

  transform(value: number): string {
    return this.statuses[value] ?? 'Desconhecido';
  }
}
