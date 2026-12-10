"use strict";
// MULTIPLE INHERITANCE USING INTERFACES
// TypeScript classes cannot extend more than one class.
// A class can implement multiple interfaces, as shown below.
Object.defineProperty(exports, "__esModule", { value: true });
class AllInOnePrinter {
    constructor(model) {
        this.model = model;
    }
    printDocument() {
        console.log(`${this.model}: Printing document.`);
    }
    scanDocument() {
        console.log(`${this.model}: Scanning document.`);
    }
}
const printer = new AllInOnePrinter("HP Smart Tank");
console.log("--- Multiple Inheritance (Interfaces) ---");
printer.printDocument();
printer.scanDocument();
