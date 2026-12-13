export function LogMethod(target, propertyKey, descriptor) {
    const originalMethod = descriptor.value;
    descriptor.value = function (...args) {
        console.log(`Method Executed: ${propertyKey}`);
        return originalMethod.apply(this, args);
    };
}
//# sourceMappingURL=LogMethod.js.map