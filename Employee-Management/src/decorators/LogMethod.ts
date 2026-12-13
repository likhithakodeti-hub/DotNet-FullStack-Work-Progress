export function LogMethod(
    target: object,
    propertyKey: string,
    descriptor: PropertyDescriptor
): void {

    const originalMethod = descriptor.value as
        (...args: unknown[]) => unknown;

    descriptor.value = function (
        this: unknown,
        ...args: unknown[]
    ) {

        console.log(`Method Executed: ${propertyKey}`);

        return originalMethod.apply(this, args);
    };
}