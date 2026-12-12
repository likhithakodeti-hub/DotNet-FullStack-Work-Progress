
import { User } from "./User.js";
import type { Product } from "./Product.js";
import { Storage } from "../generics/Storage.js";
import { ShoppingUtils } from "../utils/ShoppingUtils.js";

export interface Order {
    orderId: string;
    customerId: number;
    productName: string;
    quantity: number;
    couponCode?: string;
    totalAmount: number;
    discount: number;
    finalAmount: number;
}

export class Customer extends User {

    private productStorage: Storage<Product>;
    private orderStorage: Storage<Order>;

    constructor(
        userId: number,
        name: string,
        email: string,
        productStorage: Storage<Product>,
        orderStorage: Storage<Order>
    ) {
        super(userId, name, email);

        this.productStorage = productStorage;
        this.orderStorage = orderStorage;
    }

    public override displayRole(): void {
        console.log(
            `Name: ${this.name}, Role: Customer, Status: ${this.accountStatus}`
        );
    }

    public viewProducts(): void {
        console.log("\nAvailable Products:");

        const products = this.productStorage.getAllItems();

        if (products.length === 0) {
            console.log("No products available.");
            return;
        }

        products.forEach(product => {
            product.displayProduct();
        });
    }

    // Method overloading signatures
    public placeOrder(productName: string): void;

    public placeOrder(
        productName: string,
        quantity: number
    ): void;

    public placeOrder(
        productName: string,
        quantity: number,
        couponCode: string
    ): void;

    // Method implementation
    public placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): void {

        const product = this.productStorage
            .getAllItems()
            .find(
                item =>
                    item.getProductName().toLowerCase() ===
                    productName.toLowerCase()
            );

        if (!product) {
            console.log(`${productName} is not available.`);
            return;
        }

        if (!Number.isInteger(quantity) || quantity <= 0) {
            console.log("Quantity must be a positive whole number.");
            return;
        }

        const totalAmount = ShoppingUtils.calculateTotal(
            product.getPrice(),
            quantity
        );

        const discount = ShoppingUtils.calculateDiscount(
            totalAmount,
            couponCode
        );

        const finalAmount = totalAmount - discount;

        const order: Order = {
            orderId: ShoppingUtils.generateOrderId(),
            customerId: this.userId,
            productName: product.getProductName(),
            quantity: quantity,
            ...(couponCode ? { couponCode } : {}),
            totalAmount: totalAmount,
            discount: discount,
            finalAmount: finalAmount
        };

        this.orderStorage.addItem(order);

        console.log("\nOrder Placed Successfully!");
        console.log("Order ID:", order.orderId);
        console.log("Product:", order.productName);
        console.log("Quantity:", order.quantity);
        console.log("Total Amount: ₹", order.totalAmount);
        console.log("Discount: ₹", order.discount);
        console.log("Final Amount: ₹", order.finalAmount);
    }
}
