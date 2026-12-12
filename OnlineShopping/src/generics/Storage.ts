export class Storage<T> {
    private items: T[] = [];

    public addItem(item: T): void {
        this.items.push(item);
    }

    public getItem(index: number): T {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid index.");
        }

        return this.items[index]!;
    }

    public getAllItems(): T[] {
        return [...this.items];
    }

    public clear(): void {
        this.items = [];
    }

    public getCount(): number {
        return this.items.length;
    }
}
