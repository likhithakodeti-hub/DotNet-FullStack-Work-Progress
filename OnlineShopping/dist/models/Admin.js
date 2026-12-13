import { User } from "./User.js";
export class Admin extends User {
    constructor(userId, name, email, productStorage) {
        super(userId, name, email);
        this.productStorage = productStorage;
    }
    displayRole() {
        console.log(`Name: ${this.name}, Role: Admin, Status: ${this.accountStatus}`);
    }
    addProduct(product) {
        this.productStorage.addItem(product);
        console.log(`${product.getProductName()} added successfully.`);
    }
    updateProduct(productId, productName, price) {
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
    deleteProduct(productId) {
        const products = this.productStorage.getAllItems();
        const index = products.findIndex(item => item.getProductId() === productId);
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
//# sourceMappingURL=Admin.js.map