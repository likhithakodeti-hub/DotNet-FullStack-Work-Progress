export class User {
    constructor(userId, name, email) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.accountStatus = "Active";
    }
    login() {
        console.log(`${this.name} logged in successfully.`);
    }
}
//# sourceMappingURL=User.js.map