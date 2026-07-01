export interface Cart {
  id: string;
  userId: string;
  productId: string;
  companyId: string;
  branchId: string;
  cartDate: string;
  totalAmount: number;
  quantityOfProducts: number;
  discount: number;
  discountTotalValue: number;
  originalTotalValue: number;
  status: CartStatus;
  user?: any;
  product?: any;
  branch?: any;
}

export interface CreateCartRequest {
  companyId: string;
  branchId: string;
  productId: string;
  quantityOfProducts: number;
  status: CartStatus;
}

export interface UpdateCartRequest {
  companyId: string;
  branchId: string;
  productId: string;
  quantityOfProducts: number;
  status: CartStatus;
}

export enum CartStatus {
  Unknown = 0,
  Created = 1,
  Confirm = 2,
  Cancelled = 3
}
