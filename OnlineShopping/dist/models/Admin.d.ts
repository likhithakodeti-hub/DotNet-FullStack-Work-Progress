import { User } from "./User.js";
import type { Product } from "./Product.js";
import type { ProductOperations } from "../interfaces/ProductOperations.js";
import { Storage } from "../generics/Storage.js";
export declare class Admin extends User implements ProductOperations {
    private productStorage;
    constructor(userId: number, name: string, email: string, productStorage: Storage<Product>);
    displayRole(): void;
    addProduct(product: Product): void;
    updateProduct(productId: number, productName: string, price: number): void;
    deleteProduct(productId: number): void;
}
//# sourceMappingURL=Admin.d.ts.map