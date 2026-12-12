import { User } from "./User.js";
import { ShoppingUtils } from "../utils/ShoppingUtils.js";
export class Customer extends User {
    constructor(userId, name, email, productStorage, orderStorage) {
        super(userId, name, email);
        this.productStorage = productStorage;
        this.orderStorage = orderStorage;
    }
    displayRole() {
        console.log(`Name: ${this.name}, Role: Customer, Status: ${this.accountStatus}`);
    }
    viewProducts() {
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
    // Method implementation
    placeOrder(productName, quantity = 1, couponCode) {
        const product = this.productStorage
            .getAllItems()
            .find(item => item.getProductName().toLowerCase() ===
            productName.toLowerCase());
        if (!product) {
            console.log(`${productName} is not available.`);
            return;
        }
        if (!Number.isInteger(quantity) || quantity <= 0) {
            console.log("Quantity must be a positive whole number.");
            return;
        }
        const totalAmount = ShoppingUtils.calculateTotal(product.getPrice(), quantity);
        const discount = ShoppingUtils.calculateDiscount(totalAmount, couponCode);
        const finalAmount = totalAmount - discount;
        const order = {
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
//# sourceMappingURL=Customer.js.map