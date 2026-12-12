import { Product } from "./models/Product.js";
import { Admin } from "./models/Admin.js";
import { Customer } from "./models/Customer.js";
import type { Order } from "./models/Customer.js";
import type { User } from "./models/User.js";
import { Storage } from "./generics/Storage.js";
import { ShoppingUtils } from "./utils/ShoppingUtils.js";

// Creating generic storage
const productStorage = new Storage<Product>();
const customerStorage = new Storage<Customer>();
const orderStorage = new Storage<Order>();

// Creating Admin
const admin = new Admin(
    1,
    "Likhitha",
    "admin@gmail.com",
    productStorage
);

console.log("\nADMIN");
admin.login();
admin.displayRole();

// Admin adds products
console.log("\nADD PRODUCTS");

const laptop = new Product(101, "Laptop", 50000);
const mobile = new Product(102, "Mobile", 20000);
const headphones = new Product(103, "Headphones", 1500);

admin.addProduct(laptop);
admin.addProduct(mobile);
admin.addProduct(headphones);

// Admin updates a product
console.log("\nUPDATE PRODUCT");

admin.updateProduct(103, "Wireless Headphones", 2000);

// Admin deletes a product
console.log("\nDELETE PRODUCT");

admin.deleteProduct(102);

// Creating Customer
const customer = new Customer(
    2,
    "Sai",
    "sai@gmail.com",
    productStorage,
    orderStorage
);

// Storing customer in generic storage
customerStorage.addItem(customer);

console.log("\nCUSTOMER");

customer.login();
customer.displayRole();

// Customer views products
customer.viewProducts();

// Customer places orders using all three overloaded formats
console.log("\nPLACE ORDERS");

customer.placeOrder("Laptop");

customer.placeOrder("Wireless Headphones", 2);

customer.placeOrder("Laptop", 1, "SAVE10");

// Display all orders
console.log("\nORDER DETAILS ");

orderStorage.getAllItems().forEach(order => {
    console.log(order);
});

// Demonstrating polymorphism
console.log("\nPOLYMORPHISM ");

const users: User[] = [admin, customer];

users.forEach(user => {
    user.displayRole();
});

// Demonstrating generic storage
console.log("\nSTORAGE DETAILS");

console.log("Total Products:", productStorage.getCount());
console.log("Total Customers:", customerStorage.getCount());
console.log("Total Orders:", orderStorage.getCount());

// Demonstrating namespace utility methods
console.log("\nSHOPPING UTILITIES ");

const total = ShoppingUtils.calculateTotal(1000, 2);
const discount = ShoppingUtils.calculateDiscount(total, "SAVE10");
const orderId = ShoppingUtils.generateOrderId();

console.log("Total Amount: ₹", total);
console.log("Discount: ₹", discount);
console.log("Final Amount: ₹", total - discount);
console.log("Generated Order ID:", orderId);
