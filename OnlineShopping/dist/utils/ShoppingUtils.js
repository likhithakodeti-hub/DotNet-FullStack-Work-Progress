export var ShoppingUtils;
(function (ShoppingUtils) {
    let orderCounter = 1000;
    function calculateTotal(price, quantity) {
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    function calculateDiscount(total, couponCode) {
        if (couponCode === "SAVE10") {
            return total * 0.10;
        }
        else if (couponCode === "SAVE15") {
            return total * 0.15;
        }
        return 0;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    function generateOrderId() {
        orderCounter++;
        return `ORD${orderCounter}`;
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (ShoppingUtils = {}));
//# sourceMappingURL=ShoppingUtils.js.map