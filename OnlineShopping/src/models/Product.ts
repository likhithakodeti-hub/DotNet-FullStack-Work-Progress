
export class Product {
    private productId: number;
    private productName: string;
    private price: number;

    constructor(productId: number, productName: string, price: number) {
        this.productId = productId;
        this.productName = productName;
        this.price = 0;

        this.setPrice(price);
    }

    public getProductId(): number {
        return this.productId;
    }

    public setProductId(productId: number): void {
        if (productId <= 0) {
            throw new Error("Product ID must be positive.");
        }
        this.productId = productId;
    }

    public getProductName(): string {
        return this.productName;
    }

    public setProductName(productName: string): void {
        if (productName.trim() === "") {
            throw new Error("Product name cannot be empty.");
        }
        this.productName = productName;
    }

    public getPrice(): number {
        return this.price;
    }

    public setPrice(price: number): void {
        if (price < 0) {
            throw new Error("Price cannot be negative.");
        }
        this.price = price;
    }

    public displayProduct(): void {
        console.log(
            `ID: ${this.productId}, Name: ${this.productName}, Price: ₹${this.price}`
        );
    }
}
