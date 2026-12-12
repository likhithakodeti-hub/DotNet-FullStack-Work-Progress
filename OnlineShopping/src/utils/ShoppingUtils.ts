
export namespace ShoppingUtils {

    let orderCounter: number = 1000;

    export function calculateTotal(
        price: number,
        quantity: number
    ): number {
        return price * quantity;
    }

    export function calculateDiscount(
        total: number,
        couponCode?: string
    ): number {
        if (couponCode === "SAVE10") {
            return total * 0.10;
        } else if (couponCode === "SAVE15") {
            return total * 0.15;
        }

        return 0;
    }

    export function generateOrderId(): string {
        orderCounter++;
        return `ORD${orderCounter}`;
    }
}
