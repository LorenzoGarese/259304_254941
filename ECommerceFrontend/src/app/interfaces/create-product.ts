import { Brand } from "./brand";
import { Category } from "./category";
import { ProductColor } from "./productColor";

export interface ICreateProduct {
    id: number;
    price: number;
    name: string;
    description: string;
    brand: Brand;
    category: Category;
    colors: ProductColor[];
}