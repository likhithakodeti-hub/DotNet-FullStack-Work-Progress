
import { User } from "./User.js";
import type { Product } from "./Product.js";
import type { ProductOperations } from "../interfaces/ProductOperations.js";
import { Storage } from "../generics/Storage.js";

export class Admin extends User implements ProductOperations {

    private productStorage: Storage<Product>;

    constructor(
        userId: number,
        name: string,
        email: string,
        productStorage: Storage<Product>
    ) {
        super(userId, name, email);
        this.productStorage = productStorage;
    }

    public override displayRole(): void {
        console.log(
            `Name: ${this.name}, Role: Admin, Status: ${this.accountStatus}`
        );
    }

    public addProduct(product: Product): void {
        this.productStorage.addItem(product);
        console.log(`${product.getProductName()} added successfully.`);
    }

    public updateProduct(
        productId: number,
        productName: string,
        price: number
    ): void {

        const product = this.productStorage
            .getAllItems()
            .find(item => item.getProductId() === productId);

        if (!product) {
            console.log("Product not found.");
            return;
        }

        product.setProductName(productName);
        product.setPrice(price);

        console.log("Product updated successfully.");
    }

    public deleteProduct(productId: number): void {

        const products = this.productStorage.getAllItems();

        const index = products.findIndex(
            item => item.getProductId() === productId
        );

        if (index === -1) {
            console.log("Product not found.");
            return;
        }

        products.splice(index, 1);

        this.productStorage.clear();

        products.forEach(product => {
            this.productStorage.addItem(product);
        });

        console.log("Product deleted successfully.");
    }
}
