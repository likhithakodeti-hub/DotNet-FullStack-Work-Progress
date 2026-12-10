// MULTIPLE INHERITANCE USING INTERFACES
// TypeScript classes cannot extend more than one class.
// A class can implement multiple interfaces, as shown below.

interface Printable {
    printDocument(): void;
}

interface Scannable {
    scanDocument(): void;
}

class AllInOnePrinter implements Printable, Scannable {
    model: string;

    constructor(model: string) {
        this.model = model;
    }

    printDocument(): void {
        console.log(`${this.model}: Printing document.`);
    }

    scanDocument(): void {
        console.log(`${this.model}: Scanning document.`);
    }
}

const printer = new AllInOnePrinter("HP Smart Tank");
console.log("--- Multiple Inheritance (Interfaces) ---");
printer.printDocument();
printer.scanDocument();

export {};
