export class Storage {
    constructor() {
        this.items = [];
    }
    addItem(item) {
        this.items.push(item);
    }
    getItem(index) {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid index.");
        }
        return this.items[index];
    }
    getAllItems() {
        return [...this.items];
    }
    clear() {
        this.items = [];
    }
    getCount() {
        return this.items.length;
    }
}
//# sourceMappingURL=Storage.js.map