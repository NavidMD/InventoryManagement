export interface Product {
  id: string;
  title: string;
  serialNumber: string;
  categoryId: string;
  categoryTitle: string;
  storageBalance: number;
  unitPrice: number;
  images: ProductImagesDTO[];
}

export interface ProductImagesDTO {
  id: string;
  productId: string;
  imageUrl: string;
  displayOrder: number;
  isPrimary: boolean;
}
