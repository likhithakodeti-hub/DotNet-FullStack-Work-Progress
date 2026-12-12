export declare abstract class User {
    userId: number;
    name: string;
    email: string;
    protected accountStatus: string;
    constructor(userId: number, name: string, email: string);
    login(): void;
    abstract displayRole(): void;
}
//# sourceMappingURL=User.d.ts.map