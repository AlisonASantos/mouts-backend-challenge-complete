export interface Product {
  id: string;
  title: string;
  price: number;
  description: string;
  category: string;
  image: string;
  rating: ProductRating;
  isActive: boolean;
}

export interface ProductRating {
  rate: number;
  count: number;
}
