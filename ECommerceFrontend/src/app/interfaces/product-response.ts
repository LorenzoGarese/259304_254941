import { Brand } from "./brand";
import { Category } from "./category";
import { ProductColor } from "./productColor";

export interface IProductResponse {
    id: number;
    name: string;
    price: number;
    description: string;
    brand: Brand;
    category: Category;
    colors: ProductColor[];
}
