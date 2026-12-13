const requiredProperties = new WeakMap<object, string[]>();

export function Required(
    target: object,
    propertyKey: string
): void {

    const properties = requiredProperties.get(target) || [];

    properties.push(propertyKey);

    requiredProperties.set(target, properties);
}

export function validateRequired(instance: object): void {

    let prototype = Object.getPrototypeOf(instance);

    while (prototype && prototype !== Object.prototype) {

        const properties = requiredProperties.get(prototype) || [];

        for (const property of properties) {

            const value = Reflect.get(instance, property);

            if (
                value === undefined ||
                value === null ||
                (typeof value === "string" && value.trim() === "")
            ) {
                throw new Error(`${property} is required!`);
            }
        }

        prototype = Object.getPrototypeOf(prototype);
    }

    console.log("Required property validation successful!");
}