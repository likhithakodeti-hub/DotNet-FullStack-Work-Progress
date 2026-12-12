import type { Product } from "../models/Product.js";
export interface ProductOperations {
    addProduct(product: Product): void;
    updateProduct(productId: number, productName: string, price: number): void;
    deleteProduct(productId: number): void;
}
//# sourceMappingURL=ProductOperations.d.ts.map