import { Role } from "./role";

export class User{
    id: number;
    email: string;
    address: string;
    role: Role;

    constructor(id: number, email: string, address: string, role: Role){
        this.id = id;
        this.email = email;
        this.address = address;
        this.role = role;
    }
}
