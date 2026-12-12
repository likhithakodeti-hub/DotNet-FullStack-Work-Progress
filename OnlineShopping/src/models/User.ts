
export abstract class User {
    public userId: number;
    public name: string;
    public email: string;

    protected accountStatus: string;

    constructor(userId: number, name: string, email: string) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.accountStatus = "Active";
    }

    public login(): void {
        console.log(`${this.name} logged in successfully.`);
    }

    public abstract displayRole(): void;
}
