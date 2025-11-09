import { Brand } from "../interfaces/brand";
import { Category } from "../interfaces/category";
import { ProductColor } from "../interfaces/productColor";

export class Product {
    id: number;
    price: number;
    name: string;
    description: string;
    brand: Brand;
    category: Category;
    colors: ProductColor[];

    constructor(id: number, price: number, name: string, description: string, brand: Brand,  category: Category, colors: ProductColor[]){
        this.id = id;
        this.price = price;
        this.name = name;
        this.description = description;
        this.brand = brand;
        this.category = category;
        this.colors = colors;
    }
}