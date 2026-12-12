import { User } from "./User.js";
import type { Product } from "./Product.js";
import { Storage } from "../generics/Storage.js";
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
export declare class Customer extends User {
    private productStorage;
    private orderStorage;
    constructor(userId: number, name: string, email: string, productStorage: Storage<Product>, orderStorage: Storage<Order>);
    displayRole(): void;
    viewProducts(): void;
    placeOrder(productName: string): void;
    placeOrder(productName: string, quantity: number): void;
    placeOrder(productName: string, quantity: number, couponCode: string): void;
}
//# sourceMappingURL=Customer.d.ts.map