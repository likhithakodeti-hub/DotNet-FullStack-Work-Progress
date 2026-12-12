export class Product {
    constructor(productId, productName, price) {
        this.productId = productId;
        this.productName = productName;
        this.price = 0;
        this.setPrice(price);
    }
    getProductId() {
        return this.productId;
    }
    setProductId(productId) {
        if (productId <= 0) {
            throw new Error("Product ID must be positive.");
        }
        this.productId = productId;
    }
    getProductName() {
        return this.productName;
    }
    setProductName(productName) {
        if (productName.trim() === "") {
            throw new Error("Product name cannot be empty.");
        }
        this.productName = productName;
    }
    getPrice() {
        return this.price;
    }
    setPrice(price) {
        if (price < 0) {
            throw new Error("Price cannot be negative.");
        }
        this.price = price;
    }
    displayProduct() {
        console.log(`ID: ${this.productId}, Name: ${this.productName}, Price: ₹${this.price}`);
    }
}
//# sourceMappingURL=Product.js.map